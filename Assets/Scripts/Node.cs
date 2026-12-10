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
    [SerializeField] private GameObject zakljucan;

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

    public GameObject childObject;


    [SerializeField] SpreadOrb orbPrefab;
    bool isSpreading;

    public void AddAffected(float amount)
    {
        affected = Mathf.Clamp(affected + amount, 0f, numOfPeople);
        chaos = affected / numOfPeople;
        UpdateColor();
        CheckThresholds();
    }

    void CheckThresholds()
    {
        if (chaosStage >= thresholdCheck.Length || chaos < thresholdCheck[chaosStage]) return;

        bool isGood = chaosStage == 2 || chaosStage == 4 ? true : false;

        UIMessageHandler.Instance.ShowMessage(messages[chaosStage], isGood ? MessageMood.Positive : MessageMood.Negative);
        chaosStage++;

        if (chaosStage == 1 || chaosStage == 2) perClick++;
        else if (chaosStage == 3 || chaosStage == 5) constLoseRate += 2;
        else if (chaosStage == 4) isSpreading = true;
    }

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

        if (Simulation.Instance.chaos >= Simulation.Instance.globalChaosNeeded && chaos >= 0.95f && protect == 0f)
        {
            lokot.SetActive(true);
        }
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
            if (Time.deltaTime == 0f) return;
            if (Simulation.Instance.chaos >= Simulation.Instance.globalChaosNeeded && chaos >= 0.95f && protect == 0f)
            {
                protect = 1000;
                zakljucan.SetActive(true);
                Simulation.Instance.LockCountry();
            }


        }
        else if(e.button == PointerEventData.InputButton.Left)
        {
            if (Time.deltaTime == 0f) return;
            //gameManager.Click();
            //Apply();

            affected += perClick;

            affected = Mathf.Clamp(affected, 0f, numOfPeople);

            chaos = affected / numOfPeople;
            UpdateColor();
            CheckThresholds();
            

        }
    }

    public int NextCost(Stat s) => upgradeTable.GetNextCost(s, levels[(int)s]);   // -1 = maxed

    public bool CanUpgrade(Stat s)
    {
        int cost = NextCost(s);
        if (cost < 0) return false;                                  // max level
        if (gameManager.GetPoints() < cost) return false;          // can't afford
        return true;
    }

    public void Tick()
    {
        losePerTick = constLoseRate + Simulation.Instance.globalLosePerTick - protect;
        if (isSpreading)
            foreach (var n in neighbors)
                Instantiate(orbPrefab).Launch(this, n);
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
       

    }
   
}