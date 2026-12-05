using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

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
    public float truthRate = 0.003f;
    public float noticeThreshold = 0.2f;
    [Min(0.1f)] public float growthCurve = 1f;   // p: <1 front-loaded, >1 back-loaded

    // internal float so slow rates still accumulate
    float affected;
    float pending;                                // buffer for Tick -> Apply
    int dangerLevel;
    float pointsTreahshold;
    GameManager gameManager;

    public int numOfAffectedPepole => Mathf.FloorToInt(affected);
    public int DangerLevel => dangerLevel;
    float SusceptibleFraction => Mathf.Clamp01((numOfPeople - affected) / numOfPeople);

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
            gameManager.ShowNodeStats(this);
    }

    void SetStartingNode()
    {
        nodeData.constGrowRate = 1;
        nodeData.growRate = 0.01f;
        nodeData.spreadRate = 0.00f;
        nodeData.undectabilityRate = 0.01f;
        nodeData.pointsGain = 0.3f;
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

    public void Apply()
    {
        affected = Mathf.Clamp(affected + pending, 0f, numOfPeople);
        pending = 0f;

        chaos = affected / numOfPeople;
        Debug.Log("Affected " + affected);
        if (pointsTreahshold > 1f)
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