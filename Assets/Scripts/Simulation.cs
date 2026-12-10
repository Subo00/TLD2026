using System.Linq;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using TMPro;
using UnityEngine.UI;



public class Simulation : MonoBehaviour
{
    public static Simulation Instance;
    [SerializeField] private TMP_Text chaosText;
    [SerializeField] GameObject endScreen;
    
    public Node[] nodes;
    public float tickInterval = 0.5f;
    float timer;

    public float chaos;           
    public float chaosGoal = 1f;
    public float globalChaosNeeded = 0.5f;
    public int globalLosePerTick = 0;

    public bool gameStarted = false;
    public bool panicStarted = false;

    public int lockedCountries = 0;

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
        buttons[0].onClick.AddListener(() => SceneController.Instance.LoadScene(SceneController.Instance.GetCurrentSceneName()));
    }
    void Update()
    {
        timer += Time.deltaTime;
        UpdateChaos();
        if (timer < tickInterval) return;
        timer = 0f;
        
        Debug.Log("Global chaos: " + chaos);

        foreach (var n in nodes) n.Tick();
        foreach (var n in nodes) n.Apply();
        //UpdateChaos();
    }

    void UpdateChaos()
    {
        chaos = nodes.Average(n => n.chaos);
        chaosText.text = "GLOBAL CHAOS " + (chaos * 100f).ToString("F0") + "%";
    }


    public void LockCountry()
    {
        lockedCountries++;
        globalChaosNeeded += 0.1f;
        globalLosePerTick++;
        if (lockedCountries == 1)
        {
            UIMessageHandler.Instance.ShowMessage("You've locked your first country\n" +
                                                 "Congradulations! Now the rest of the world\n" +
                                                 "is fighting for the truth!\n" +
                                                 "[you lose 1 lie per second in every coutnry every]\n" +
                                                 "[global chaos needed increesed by 10%]");
        }
        else if(lockedCountries == 5)
        {
            EndMessage(true);
        }
        else
        {
            UIMessageHandler.Instance.ShowMessage($"[you lose {globalLosePerTick} lie per second in every coutnry]\n" +
                                                 "[global chaos needed increesed by 10%]");
        }
    }

    private void EndMessage(bool isWin)
    {
        endScreen.gameObject.SetActive(true);
        Time.timeScale = 0f;
        endScreen.GetComponentInChildren<TextMeshProUGUI>().text = isWin ? "You win!" : "You lose!";

    }
}