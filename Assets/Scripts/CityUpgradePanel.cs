using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class CityUpgradePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI constGrowRate;
    [SerializeField] private TextMeshProUGUI constSpreadRate;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI growRate;
    [SerializeField] private TextMeshProUGUI spreadRate;
    [SerializeField] private TextMeshProUGUI pointsGain;
    [SerializeField] private TextMeshProUGUI undectabilityRate;
   
    [SerializeField] private TextMeshProUGUI constGrowRateCost;
    [SerializeField] private TextMeshProUGUI constSpreadRateCost;
    [SerializeField] private TextMeshProUGUI growRateCost;
    [SerializeField] private TextMeshProUGUI spreadRateCost;
    [SerializeField] private TextMeshProUGUI pointsGainCost;
    [SerializeField] private TextMeshProUGUI undectabilityRateCost;

    Node currentNode = null;





    public void UpdatePanel(Node node)
    {
        NodeData data = node.nodeData;
        currentNode = node;

        nameText.text = data.name;
        constGrowRate.text = data.constGrowRate.ToString();
        constSpreadRate.text = data.constSpreadRate.ToString();
        growRate.text = data.growRate.ToString();
        spreadRate.text = data.spreadRate.ToString();
        pointsGain.text = data.pointsGain.ToString();
        undectabilityRate.text = data.undectabilityRate.ToString();

        constGrowRateCost.text = ReturnString(Stat.ConstGrowRate);
        constSpreadRateCost.text = ReturnString(Stat.ConstSpreadRate);
        growRateCost.text = ReturnString(Stat.GrowRate);
        spreadRateCost.text = ReturnString(Stat.GrowRate);
        pointsGainCost.text = ReturnString(Stat.PointsGain);

    }
    
    private string ReturnString(Stat stat)
    {
        if (currentNode.NextCost(stat) == -1) return "X";
        return currentNode.NextCost(stat).ToString();
    }
}
