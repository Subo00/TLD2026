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
    public float dropRate;
    public int clickRate;
    public void SetData()
    {
        clickRate = 1;
        growRate = 0f;
        spreadRate = 0f;
        dropRate = 0f;
    }
}

[RequireComponent(typeof(Collider))]
public class Node : MonoBehaviour, IPointerClickHandler
{
    public List<Node> neighbors = new();
    public NodeData nodeData;

    public int numOfPeople = 10000;
    [Range(0f, 1f)] public float chaos;


    // internal float so slow rates still accumulate
    float affected = 0f;
    float incomingChaos = 0f;
    float pointsTreahshold = 0f;
    float grow = 0f;
    GameManager gameManager;

    public UpgradeTable upgradeTable;   // same asset on every node (or a variant)
    int[] levels;                       // one entry per Stat, stays with the node

    public int numOfAffectedPeople => Mathf.FloorToInt(affected);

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
        RefreshData();
        nodeData.name = gameObject.name;
    }

    public void OnPointerClick(PointerEventData e)
    {
    
        if(e.button == PointerEventData.InputButton.Right)
        {
            gameManager.ShowNodePanel(this);
        }
        else if(e.button == PointerEventData.InputButton.Left)
        {
            gameManager.AddPoints(nodeData.clickRate);
            affected += nodeData.clickRate;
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

    public bool TryUpgrade(Stat s)
    {
        int cost = NextCost(s);
        if (cost < 0) return false;                                  // max level
        if (gameManager.GetPoints() < cost) return false;          // can't afford

        gameManager.RemovePoints(cost);
        levels[(int)s]++;
        RefreshData();
        return true;
    }

    void RefreshData()
    {
        nodeData.growRate = upgradeTable.GetValue(Stat.GrowRate, levels[(int)Stat.GrowRate]);
        nodeData.spreadRate = upgradeTable.GetValue(Stat.SpreadRate, levels[(int)Stat.SpreadRate]);
        nodeData.dropRate = upgradeTable.GetValue(Stat.PointsGain, levels[(int)Stat.PointsGain]);
        nodeData.clickRate = Mathf.RoundToInt(upgradeTable.GetValue(Stat.ClickRate, levels[(int)Stat.ClickRate]));
    }

    public void Tick()
    {
        grow = affected * nodeData.growRate;
        
        foreach(var n in neighbors)
        {
            n.incomingChaos += affected * nodeData.spreadRate;
        }

        pointsTreahshold += nodeData.dropRate;
        
    }

    void UpdateColor()
    {
        Color c = Color.Lerp(calmColor, chaosColor, chaos);
        block.SetColor(BaseColorId, c);
        block.SetColor(ColorId, c);
        foreach (var r in renderers) r.SetPropertyBlock(block);
    }

    public void Apply()
    {

        gameManager.AddPoints(grow);
        gameManager.AddPoints(incomingChaos);


        affected += grow;
        affected += incomingChaos;
        affected = Mathf.Clamp(affected, 0f, numOfPeople);

        grow = 0f;
        incomingChaos = 0f;

        chaos = affected / numOfPeople;
        UpdateColor();
        //Debug.Log("Affected " + affected);
        //Debug.Log("chaos " + chaos);

        if(chaos >= 0.2f*(chaosStage + 1))
        {
            UIMessageHandler.Instance.ShowMessage(messages[chaosStage]);
            chaosStage++;
        }

        while (pointsTreahshold > 1f)
        {
            pointsTreahshold -= 1f;
            DropPoint();
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.gray;
        foreach (var n in neighbors)
            if (n) Gizmos.DrawLine(transform.position, n.transform.position);
    }

    public void DropPoint()
    {
        GameObject drop = Instantiate(gameManager.upgradePointPrefab, transform.position, Quaternion.identity);
        Vector3 dir = new Vector3(Random.Range(-1f, 1f), 0.5f, Random.Range(-1f, 1f));
        drop.GetComponent<UpgradePoint>().LaunchInDirection(dir, 3f);
    }
}