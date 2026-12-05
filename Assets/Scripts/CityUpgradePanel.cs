using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CityUpgradePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI clickRate;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI growRate;
    [SerializeField] private TextMeshProUGUI spreadRate;
   
    [SerializeField] private TextMeshProUGUI clickRateCost;
    [SerializeField] private TextMeshProUGUI growRateCost;
    [SerializeField] private TextMeshProUGUI spreadRateCost;

    [SerializeField] private Slider slider;
    Node currentNode = null;



    public void UpdatePanel(Node node)
    {
        NodeData data = node.nodeData;
        currentNode = node;

        nameText.text = data.name;
        clickRate.text = data.clickRate.ToString();
        growRate.text = data.growRate.ToString();
        spreadRate.text = data.spreadRate.ToString();

        clickRateCost.text = ReturnString(Stat.ClickRate);
        growRateCost.text = ReturnString(Stat.GrowRate);
        spreadRateCost.text = ReturnString(Stat.SpreadRate);

        slider.value = node.chaos;
    }
    
    private string ReturnString(Stat stat)
    {
        if (currentNode.NextCost(stat) == -1) return "X";
        return currentNode.NextCost(stat).ToString();
    }
}
