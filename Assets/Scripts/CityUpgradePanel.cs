using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CityUpgradePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI growRate;
    [SerializeField] private TextMeshProUGUI spreadRate;
    [SerializeField] private TextMeshProUGUI pointsGain;
    [SerializeField] private TextMeshProUGUI undectabilityRate;



    public void UpdatePanel(NodeData data)
    {
        nameText.text = data.name;
        growRate.text = data.growRate.ToString();
        spreadRate.text = data.spreadRate.ToString();
        pointsGain.text = data.pointsGain.ToString();
        undectabilityRate.text = data.undectabilityRate.ToString();
    }
}
