using System.Linq;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using TMPro;
using UnityEngine.UI;



public class Simulation : MonoBehaviour
{
    public static Simulation Instance;

    [SerializeField] GameObject endScreen;
    
    public Node[] nodes;
    public float tickInterval = 0.5f;
    float timer;

    public float chaos;           
    public float chaosGoal = 0.9f;
    public int chaosCounter = 0;

    public bool gameStarted = false;
    public bool panicStarted = false;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this.gameObject);

        nodes = FindObjectsByType<Node>(FindObjectsSortMode.None);
    }

    private void Start()
    {
        Button[] buttons = new Button[2];
        buttons = endScreen.GetComponentsInChildren<Button>();
        buttons[0].onClick.AddListener(() => SceneController.Instance.LoadStartMenu());
        buttons[1].onClick.AddListener(() => SceneController.Instance.LoadScene(SceneController.Instance.GetCurrentSceneName()));
    }
    void Update()
    {
        timer += Time.deltaTime;

        if (timer < tickInterval) return;
        timer = 0f;
        UpdateChaos();
        Debug.Log("Global chaos: " + chaos);

        foreach (var n in nodes) n.Tick();
        foreach (var n in nodes) n.Apply();
        //UpdateChaos();
    }

    void UpdateChaos()
    {
        chaos = nodes.Average(n => n.chaos);
        
        if (chaos >= chaosGoal) EndMessage(true);
        if (panicStarted && chaos < 0.04f) EndMessage(false);
    }

    private void EndMessage(bool isWin)
    {
        endScreen.gameObject.SetActive(true);
        Time.timeScale = 0f;
        endScreen.GetComponentInChildren<TextMeshProUGUI>().text = isWin ? "You win!" : "You lose!";

    }
}