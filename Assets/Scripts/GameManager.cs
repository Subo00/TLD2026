using TMPro;
using UnityEngine;
using UnityEngine.UI;


public enum Stat
{
    ConstGrowRate,
    ConstSpreadRate,
    GrowRate,
    SpreadRate,
    PointsGain,
    Undetectability
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private int upgradePoints = 0;
    [SerializeField] private Button pause;
    [SerializeField] private TextMeshProUGUI upText;
    public GameObject upgradePointPrefab;
    [SerializeField] private GameObject UpgradesPanel;



    [SerializeField] private Button buttonGrowRate;
    [SerializeField] private Button buttonConstGrowRate;
    [SerializeField] private Button buttonSpreadRate;
    [SerializeField] private Button buttonConstSpreadRate;
    [SerializeField] private Button buttonPointsGain;
    //[SerializeField] private Button buttonUndectabilityRate;
    private Node currentNode = null;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this.gameObject);
    }


    private void Start()
    {
        pause.onClick.AddListener(PauseGame);
        buttonConstGrowRate.onClick.AddListener(() => UpgradeStat(Stat.ConstGrowRate));
        buttonConstSpreadRate.onClick.AddListener(() => UpgradeStat(Stat.ConstSpreadRate));

        buttonGrowRate.onClick.AddListener(() => UpgradeStat(Stat.GrowRate));
        buttonSpreadRate.onClick.AddListener(() => UpgradeStat(Stat.SpreadRate));
        buttonPointsGain.onClick.AddListener(() => UpgradeStat(Stat.PointsGain));
    }

    public void AddPoints()
    {
        upgradePoints++;
        upText.text = "Upgrade Points: " + upgradePoints;
    }

    public int GetPoints() { return upgradePoints; }
    public void RemovePoints(int value)
    {
        upgradePoints -= value;
        upText.text = "Upgrade Points: " + upgradePoints;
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
        pause.enabled = false;
        currentNode = node;
        EnableButtons();
        SetPause(true);
    }

    private void EnableButtons()
    {
        buttonGrowRate.enabled = currentNode.CanUpgrade(Stat.GrowRate);
        buttonConstGrowRate.enabled = currentNode.CanUpgrade(Stat.ConstGrowRate);
        buttonConstSpreadRate.enabled = currentNode.CanUpgrade(Stat.ConstSpreadRate);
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
}
