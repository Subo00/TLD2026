using TMPro;
using UnityEngine;
using UnityEngine.UI;


public enum Stat
{
    ClickRate,
    ConstSpreadRate,
    GrowRate,
    SpreadRate,
    PointsGain,
    Undetectability
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private Button pause;
    [SerializeField] private TextMeshProUGUI upText;
    public GameObject upgradePointPrefab;
    [SerializeField] private GameObject UpgradesPanel;



    [SerializeField] private Button buttonGrowRate;
    [SerializeField] private Button buttonConstGrowRate;
    [SerializeField] private Button buttonSpreadRate;
    [SerializeField] private Button buttonPointsGain;
    //[SerializeField] private Button buttonUndectabilityRate;
    private Node currentNode = null;

    //Clicker
    [HideInInspector] public int clickRate = 1;
    private float count = 0;
    private int currentClickLevel = 1;
    [SerializeField] private Button buttonUpgradeClick;
    [SerializeField] private TextMeshProUGUI UpgradeText;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this.gameObject);
    }



    private void Start()
    {
        pause.onClick.AddListener(PauseGame);
        buttonConstGrowRate.onClick.AddListener(() => UpgradeStat(Stat.ClickRate));

        buttonGrowRate.onClick.AddListener(() => UpgradeStat(Stat.GrowRate));
        buttonSpreadRate.onClick.AddListener(() => UpgradeStat(Stat.SpreadRate));
        buttonPointsGain.onClick.AddListener(() => UpgradeStat(Stat.PointsGain));

        clickRate = currentClickLevel;//Fib(currentClickLevel);
        UpdateUI();
    }

    public void UpgradeClick()
    {
        count -= Mathf.Pow(2, currentClickLevel);
        currentClickLevel++;
        clickRate = currentClickLevel;// Fib(currentClickLevel);
        UpdateUI();

    }

    public void AddPoints(float value =1f)
    {
        count += value;
        UpdateUI();
    }

    public void Click()
    {
        count += clickRate;
        UpdateUI();
    }
    private void UpdateUI()
    {
        upText.text = "Points: " + Mathf.FloorToInt(count);
        buttonUpgradeClick.gameObject.SetActive( count >= Mathf.Pow(2, currentClickLevel));
        UpgradeText.text = "Social Media Shares: " + clickRate;
    }

    public int GetPoints() { return Mathf.FloorToInt(count); }
    public void RemovePoints(int value)
    {
        count -= value;
        UpdateUI();
    }

    public void PauseGame()
    {
        if (Time.timeScale > 0f)
        {
            Time.timeScale = 0f;
            pause.GetComponentInChildren<TextMeshProUGUI>().text = "Unpause";
        }
        else
        {
            Time.timeScale = 1;
            pause.GetComponentInChildren<TextMeshProUGUI>().text = "Pause";
        }
    }


    public void ShowNodePanel(Node node)
    {
        UpgradesPanel.SetActive(true);
        UpgradesPanel.GetComponent<CityUpgradePanel>().UpdatePanel(node);
        currentNode = node;
        EnableButtons();
        SetPause(true);
    }

    private void EnableButtons()
    {
        buttonGrowRate.enabled = currentNode.CanUpgrade(Stat.GrowRate);
        buttonConstGrowRate.enabled = currentNode.CanUpgrade(Stat.ClickRate);
        buttonPointsGain.enabled = currentNode.CanUpgrade(Stat.PointsGain);
        buttonSpreadRate.enabled = currentNode.CanUpgrade(Stat.SpreadRate);
    }

    public void ClosePanel()
    {
        UpgradesPanel.SetActive(false);
        pause.enabled = true;
        currentNode = null;

        SetPause(false);
    }

    public void SetPause(bool isPause)
    {
        Time.timeScale = isPause ? 0f : 1f;
        pause.enabled = !isPause;
    }

    public void UpgradeStat(Stat type)
    {
        currentNode.TryUpgrade(type);
        UpgradesPanel.GetComponent<CityUpgradePanel>().UpdatePanel(currentNode);
        EnableButtons();
    }


    public static int Fib(int n)
    {
        if (n <= 1) return n;

        int a = 0, b = 1;
        for (int i = 2; i <= n; i++)
        {
            int next = a + b;
            a = b;
            b = next;
        }
        return b;
    }
}
