using System.Collections;
using TMPro;
using UnityEngine;

public class DialogeBoxMB : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI speechText;

    [Header("Time")]
    [SerializeField] private float speechSpeed = 0.04f;
    [SerializeField] private float punctuationPause = 0.25f;

    private Coroutine typing;

    public bool IsTyping => typing != null;

    private void Awake()
    {
        panel.SetActive(false);
    }

    public void Open()
    {
        panel.SetActive(true);
    }

    public void Close()
    {
        if (typing != null) StopCoroutine(typing);
        typing = null;

        speechText.text = string.Empty;
        panel.SetActive(false);
    }

    public void ShowSpeech(string speech)
    {
        if (typing != null) StopCoroutine(typing);

        typing = StartCoroutine(Type(speech));
    }

    public void Skip()
    {
        if (typing == null) return;

        StopCoroutine(typing);
        typing = null;

        speechText.maxVisibleCharacters = speechText.text.Length;
    }

    private IEnumerator Type(string speech)
    {
        speechText.text = speech;
        speechText.maxVisibleCharacters = 0;

        for (int i = 1; i <= speech.Length; i++)
        {
            speechText.maxVisibleCharacters = i;

            char letter = speech[i - 1];
            bool isPunctuation = letter == '.' || letter == ',' || letter == '?' || letter == '!';

            yield return new WaitForSeconds(isPunctuation ? punctuationPause : speechSpeed);
        }

        typing = null;
    }
}