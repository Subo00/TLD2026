using UnityEngine;
using TMPro;

public class Hover : MonoBehaviour
{
    public static Hover Instance { get; private set; }

    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform panel;   // the hover image
    [SerializeField] private TMP_Text nameText;        // child of the panel
    [SerializeField] private TMP_Text chaosText;        // child of the panel
    [SerializeField] private Vector2 offset = new Vector2(16f, -16f);

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        panel.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!panel.gameObject.activeSelf) return;

        Vector2 pos = (Vector2)Input.mousePosition + offset;

        // Keep the panel on screen
        float w = panel.rect.width * canvas.scaleFactor;
        float h = panel.rect.height * canvas.scaleFactor;
        pos.x = Mathf.Min(pos.x, Screen.width - w);
        pos.y = Mathf.Max(pos.y, h);

        panel.position = pos; // works for Screen Space - Overlay
    }

    public void Show(string text, float chaosPercentage)
    {
        // TODO: fill label / format content using text and chaosPercentage
        panel.gameObject.SetActive(true);
        nameText.text = text;
        chaosText.text = "chaos: " + (chaosPercentage * 100f).ToString("F0") + "%";
    }

    public void Hide()
    {
        panel.gameObject.SetActive(false);
    }
}