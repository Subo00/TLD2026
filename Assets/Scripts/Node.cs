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
    public int constSpreadRate;
    public float pointsGain;
    public float undectabilityRate;
    public int constGrowRate;
    public void SetData()
    {
        constGrowRate = 0;
        growRate = 0f;
        spreadRate = 0f;
        pointsGain = 0f;
        undectabilityRate = 0f;
        constSpreadRate = 0;
    }
}

[RequireComponent(typeof(Collider))]
public class Node : MonoBehaviour, IPointerClickHandler
{
    public List<Node> neighbors = new();
    public NodeData nodeData;

    public int numOfPeople = 10000;
    [Range(0f, 1f)] public float chaos;

    public int constTruthRate = 2;
    public float truthRate = 0.03f;
    public float noticeThreshold = 0.2f;
    [Min(0.1f)] public float growthCurve = 1f;   // p: <1 front-loaded, >1 back-loaded

    // internal float so slow rates still accumulate
    float affected;
    float pending;                                
    int dangerLevel;
    float pointsTreahshold;
    GameManager gameManager;

    public UpgradeTable upgradeTable;   // same asset on every node (or a variant)
    int[] levels;                       // one entry per Stat, stays with the node

    public int numOfAffectedPepole => Mathf.FloorToInt(affected);
    public int DangerLevel => dangerLevel;
    float SusceptibleFraction => Mathf.Clamp01((numOfPeople - affected) / numOfPeople);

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
        nodeData.name = gameObject.name;
    }

    public void OnPointerClick(PointerEventData e)
    {
    
        if (!Simulation.Instance.gameStarted)
        {
            SetStartingNode();
            Simulation.Instance.gameStarted = true;
        }
        else
            gameManager.ShowNodePanel(this);
    }

    void SetStartingNode()
    {
        levels[(int)Stat.ConstGrowRate] = 1;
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
        nodeData.constSpreadRate = Mathf.RoundToInt(upgradeTable.GetValue(Stat.ConstSpreadRate, levels[(int)Stat.ConstSpreadRate]));
        nodeData.pointsGain = upgradeTable.GetValue(Stat.PointsGain, levels[(int)Stat.PointsGain]);
        nodeData.undectabilityRate = upgradeTable.GetValue(Stat.Undetectability, levels[(int)Stat.Undetectability]);
        nodeData.constGrowRate = Mathf.RoundToInt(upgradeTable.GetValue(Stat.ConstGrowRate, levels[(int)Stat.ConstGrowRate]));
    }

    public void Tick()
    {
        float sus = SusceptibleFraction;

        // chaos growth: flat part + non-linear part
        float grow = (nodeData.constGrowRate + nodeData.growRate * affected) * Mathf.Pow(sus, growthCurve);

        // truth: nothing until danger >= 1, then scaled by danger
        float truth = 0f;
        if (dangerLevel > 0)
        {
            float strength = Mathf.Max(0f, truthRate - nodeData.undectabilityRate);
            truth = dangerLevel * (constTruthRate + strength * affected);
        }

        pending += grow;
        pending -= Mathf.Min(truth, affected);   // can't remove more than exist

        // spread only if we have anything to spread
        if (affected > 0f)
        {
            float outflow = nodeData.constSpreadRate + nodeData.spreadRate * affected;
            foreach (var n in neighbors)
                n.pending += outflow * n.SusceptibleFraction;
        }

        pointsTreahshold += nodeData.pointsGain;

        if (chaos > (noticeThreshold + nodeData.undectabilityRate) * (dangerLevel + 1))
        {
            dangerLevel++;
            Simulation.Instance.panicStarted = true;
        }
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
        affected = Mathf.Clamp(affected + pending, 0f, numOfPeople);
        pending = 0f;

        chaos = affected / numOfPeople;
        UpdateColor();
        Debug.Log("Affected " + affected);

        if(chaos >= 0.3f*(chaosStage + 1))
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