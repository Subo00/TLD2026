using TMPro;
using UnityEngine;
using UnityEngine.UI;


public enum Upgradetype { GROW_RATE, SPREAD_RATE, POINTS_GAIN, UNDECTABILITY}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private int upgradePoints = 0;
    [SerializeField] private Button pause;
    [SerializeField] private TextMeshProUGUI upText;
    public GameObject upgradePointPrefab;
    [SerializeField] private GameObject UpgradesPanel;



    [SerializeField] private Button buttonGrowRate;
    [SerializeField] private Button buttonspreadRate;
    [SerializeField] private Button buttonPointsGain;
    [SerializeField] private Button buttonUndectabilityRate;
    private Node currentNode = null;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this.gameObject);
    }


    private void Start()
    {
        pause.onClick.AddListener(PauseGame);
    }

    public void AddPoints()
    {
        upgradePoints++;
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


    public void ShowNodeStats(Node node)
    {
        UpgradesPanel.SetActive(true);
        UpgradesPanel.GetComponent<CityUpgradePanel>().UpdatePanel(node.nodeData);
        pause.enabled = false;
        Time.timeScale = 0f;
    }

    public void ClosePanel()
    {
        UpgradesPanel.SetActive(false);
        pause.enabled = true;
        Time.timeScale = 1f;
    }

    public void UpgradeStat(Upgradetype type)
    {
        
    }
}
