using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIMessageHandler : MonoBehaviour
{
    public static UIMessageHandler Instance;
    [SerializeField] private GameObject messageObject;
    [SerializeField] private TextMeshProUGUI message;

    void Start()
    {
        if (Instance == null) Instance = this;
        else Destroy(this.gameObject);
    }

    public void ShowMessage(string messageToShow)
    {
        messageObject.SetActive(true);
        message.text = messageToShow;
        GameManager.Instance.SetPause(true);
    }

    public void HideMessage()
    {
        messageObject.SetActive(false);
        GameManager.Instance.SetPause(false);

    }

}
