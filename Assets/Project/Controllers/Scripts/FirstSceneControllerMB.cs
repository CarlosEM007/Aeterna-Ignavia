using System;
using System.Collections;
using UnityEngine;
using UnityEngine.LowLevel;

public class FirstSceneControllerMB : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private GameObject wife;
    [SerializeField] private Transform doorHinge;
    [SerializeField] private DialogeBoxMB dialogueBox;
    [SerializeField] private PlayerMoveMB playerMove;
    [SerializeField] private PlayerLookMB playerLook;

    [Header("Clip")]
    [SerializeField] private AudioClip doorClosing;
    [SerializeField] private AudioClip music;

    [Header("Monologue")]
    [SerializeField] private float timePerLine = 2f;

    private void Start()
    {
        AudioManagerMB.Instance.PlayMusic(music);
    }

    public void FirstSceneEvent()
    {
        Destroy(wife);

        doorHinge.localRotation = Quaternion.Euler(0, 0, 0);
        AudioManagerMB.Instance.PlaySFX(doorClosing);

        StartCoroutine(Monologue());
    }

    private IEnumerator Monologue()
    {
        string[] lines = TranslateScript.Alone();

        SetPlayerControls(false);
        dialogueBox.Open();

        foreach (string line in lines)
        {
            dialogueBox.ShowSpeech(line);

            yield return new WaitUntil(() => !dialogueBox.IsTyping);

            yield return new WaitForSeconds(timePerLine);
        }

        dialogueBox.Close();
        SetPlayerControls(true);

        // Só destrói depois que tudo terminou
        Destroy(gameObject);
    }

    private void SetPlayerControls(bool enabled)
    {
        playerMove.enabled = enabled;
        playerLook.enabled = enabled;
    }
}
