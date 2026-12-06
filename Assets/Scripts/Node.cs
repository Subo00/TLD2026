using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Random = UnityEngine.Random;
public struct NodeData
{
    public string name;
    public float growRate;
    public float spreadRate;
    public float defense;
    public void SetData()
    {
        growRate = 0f;
        spreadRate = 0f;
        defense = 0f;
    }
}

[RequireComponent(typeof(Collider))]
public class Node : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public List<Node> neighbors = new();
    public NodeData nodeData;

    public int numOfPeople = 10000;
    [Range(0f, 1f)] public float chaos;

    public float[] thresholdCheck;
    // internal float so slow rates still accumulate
    float affected = 0f;
    GameManager gameManager;

    float losePerTick = 0f;
    float constLoseRate = 0f;
    float protect = 0f;

    public UpgradeTable upgradeTable;   // same asset on every node (or a variant)
    int[] levels;                       // one entry per Stat, stays with the node
    private float perClick = 1f;
    public int numOfAffectedPeople => Mathf.FloorToInt(affected);

    [SerializeField] private GameObject lokot;

    //messages
    int chaosStage = 0;
    [SerializeField] private string[] messages;

    //Color changing
    [SerializeField] Renderer[] renderers;
    [SerializeField] Color calmColor = Color.white;
    [SerializeField] Color chaosColor = Color.red;

    MaterialPropertyBlock block;
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId = Shader.PropertyToID("_Color");

    private bool isLooping = false;

    void Awake()
    {
        levels = new int[System.Enum.GetValues(typeof(Stat)).Length];

        block = new MaterialPropertyBlock();
        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<Renderer>();
    }

    void Start()
    {
        gameManager = GameManager.Instance;
        nodeData.SetData();
       // RefreshData();
        nodeData.name = gameObject.name;
    }


    private void Update()
    {

        if (Simulation.Instance.chaos >= 0.4f && chaos >= 0.9f && protect == 0f)
            lokot.SetActive(true);
        else if (Simulation.Instance.chaos >= 0.6f && chaos >= 0.95f && protect == 1f)
            lokot.SetActive(true);
        else
            lokot.SetActive(false);


        if (!isLooping) return;
        Hover.Instance.Show(name, chaos);
    }
    //public void OnPointerEnter(PointerEventData e) => Hover.Instance.AAA(this.transform);
    public void OnPointerEnter(PointerEventData e) => isLooping = true;
    public void OnPointerExit(PointerEventData e)
    { 
        isLooping = false;
        Hover.Instance.Hide();
    }
    private void OnDisable() => Hover.Instance?.Hide();

    public void OnPointerClick(PointerEventData e)
    {
    
        if(e.button == PointerEventData.InputButton.Right)
        {
            //gameManager.ShowNodePanel(this);
            if (Simulation.Instance.chaos >= 0.4f && chaos >= 0.9f && protect == 0f)
                protect = 1f;


            if (Simulation.Instance.chaos >= 0.6f && chaos >= 0.95f && protect == 1f)
                protect = 2; 
            
            
        }
        else if(e.button == PointerEventData.InputButton.Left)
        {
            //gameManager.Click();
            //Apply();

            affected += perClick;

            affected = Mathf.Clamp(affected, 0f, numOfPeople);

            chaos = affected / numOfPeople;
            UpdateColor();

            if (chaos >= thresholdCheck[chaosStage])
            {
                UIMessageHandler.Instance.ShowMessage(messages[chaosStage]);
                //constLoseRate = GameManager.Fib(7 + chaosStage);
                
                chaosStage++;
                if (chaosStage == 3 || chaosStage == 5)
                    constLoseRate += 3;
                else if (chaosStage == 1 || chaosStage == 2 || chaosStage == 4)
                    perClick++;

                Debug.Log("chaos stage " + chaosStage);
            }

        }
    }

    void SetStartingNode()
    {
        levels[(int)Stat.ClickRate] = 1;
        levels[(int)Stat.GrowRate] = 1;
        levels[(int)Stat.Undetectability] = 1;
        levels[(int)Stat.PointsGain] = 1;
        levels[(int)Stat.ConstSpreadRate] = 1;
        levels[(int)Stat.SpreadRate] = 1;
        RefreshData();
    }



    public int GetLevel(Stat s) => levels[(int)s];

    public int NextCost(Stat s) => upgradeTable.GetNextCost(s, levels[(int)s]);   // -1 = maxed

    public bool CanUpgrade(Stat s)
    {
        int cost = NextCost(s);
        if (cost < 0) return false;                                  // max level
        if (gameManager.GetPoints() < cost) return false;          // can't afford
        return true;
    }

   

    void RefreshData()
    {
        nodeData.growRate = upgradeTable.GetValue(Stat.GrowRate, levels[(int)Stat.GrowRate]);
        nodeData.spreadRate = upgradeTable.GetValue(Stat.SpreadRate, levels[(int)Stat.SpreadRate]);
    }

    public void Tick()
    {
        losePerTick = constLoseRate - protect;

        //pointsTreahshold += dropRate;
        
    }

    void UpdateColor()
    {
        if (renderers == null || renderers.Length == 0) return;

        Color c = Color.Lerp(calmColor, chaosColor, chaos);
        block.SetColor(BaseColorId, c);
        block.SetColor(ColorId, c);
        renderers[0].SetPropertyBlock(block);
    }

    public void Apply()
    {


        //Debug.Log("lose per tick" + losePerTick);
        affected -= Mathf.Clamp(losePerTick, 0f, losePerTick);
        affected = Mathf.Clamp(affected, 0f, numOfPeople);

        losePerTick = 0f;

        chaos = affected / numOfPeople;
        UpdateColor();
        //Debug.Log("Affected " + affected);
        //Debug.Log("chaos " + chaos);


        /*
        if(chaos >= 0.2f*(chaosStage + 1))
        {
            UIMessageHandler.Instance.ShowMessage(messages[chaosStage]);
            //constLoseRate = GameManager.Fib(7 + chaosStage);
            chaosStage++;
            if(chaosStage == 3 || chaosStage == 5)
            constLoseRate++;
        }*/

    }


    void OnDrawGizmos()
    {
        Gizmos.color = Color.gray;
        foreach (var n in neighbors)
            if (n) Gizmos.DrawLine(transform.position, n.transform.position);
    }

   
}