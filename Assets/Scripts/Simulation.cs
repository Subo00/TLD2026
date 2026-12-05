using System.Linq;
using UnityEngine;



public class Simulation : MonoBehaviour
{
    public static Simulation Instance;
    public Node[] nodes;
    public float tickInterval = 0.5f;
    float timer;

    public float chaos;           
    public float chaosGoal = 0.8f;

    public float order;
    public float detectThreshold = 0.1f;
    public float orderRate = 0.01f;

    public bool gameStarted = false;
    public bool panicStarted = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this.gameObject);

        nodes = FindObjectsByType<Node>(FindObjectsSortMode.None);
    }
    //void Start() => nodes[0].Seed(0.05f);

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < tickInterval) return;
        timer = 0f;

        foreach (var n in nodes) n.Tick();
        foreach (var n in nodes) n.Apply();

        UpdateChaos();
    }

    void UpdateChaos()
    {
        chaos = nodes.Average(n => n.chaos);

        if (chaos >= chaosGoal) { Debug.Log("YOU WIN!!!!!!"); }
        if (panicStarted && chaos < 0.01f) { Debug.Log("YOU LOSE!!!!!!"); }
    }
}