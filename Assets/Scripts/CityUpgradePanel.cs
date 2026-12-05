using TMPro;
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




    public void UpdatePanel(NodeData data)
    {
        nameText.text = data.name;
        constGrowRate.text = data.constGrowRate.ToString();
        constSpreadRate.text = data.constSpreadRate.ToString();
        growRate.text = data.growRate.ToString();
        spreadRate.text = data.spreadRate.ToString();
        pointsGain.text = data.pointsGain.ToString();
        undectabilityRate.text = data.undectabilityRate.ToString();
    }
}
