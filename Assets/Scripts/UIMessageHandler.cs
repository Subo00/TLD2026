using System.Collections;
using TMPro;
using UnityEngine;

public enum MessageMood
{
    Neutral = 0,
    Negative = 1,
    Positive = 2
}

public class UIMessageHandler : MonoBehaviour
{
    public static UIMessageHandler Instance;
    [SerializeField] private GameObject messageObject;
    [SerializeField] private TextMeshProUGUI message;
    [SerializeField] private GameObject goodSprite;
    [SerializeField] private GameObject badSprite;
    [SerializeField] private float spriteDuration = 1f;

    Coroutine pending;

    void Start()
    {
        if (Instance == null) Instance = this;
        else Destroy(this.gameObject);
    }

    public void ShowMessage(string messageToShow, MessageMood mood = MessageMood.Neutral)
    {
        if (pending != null) StopCoroutine(pending);
        goodSprite.SetActive(false);
        badSprite.SetActive(false);
        pending = StartCoroutine(ShowRoutine(messageToShow, mood));
    }

    IEnumerator ShowRoutine(string messageToShow, MessageMood mood)
    {
        GameObject sprite = mood switch
        {
            MessageMood.Positive => goodSprite,
            MessageMood.Negative => badSprite,
            _ => null
        };

        if (sprite != null)
        {
            sprite.SetActive(true);
            yield return new WaitForSecondsRealtime(spriteDuration);
            sprite.SetActive(false);
        }

        messageObject.SetActive(true);
        message.text = messageToShow;
        GameManager.Instance.SetPause(true);
        pending = null;
    }

    public void HideMessage()
    {
        messageObject.SetActive(false);
        GameManager.Instance.SetPause(false);
    }
}