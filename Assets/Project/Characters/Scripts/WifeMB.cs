 using System;
using UnityEngine;
using UnityEngine.Events;

public class WifeMB : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private DialogeBoxMB dialogueBox;
    [SerializeField] private PlayerMoveMB playerMove;
    [SerializeField] private PlayerLookMB playerLook;

    [Header("Dialogue")]
    [SerializeField] private bool isFinal;
    [SerializeField] private bool Die;

    [Header("Events")]
    [SerializeField] private UnityEvent onDialogueEnd;

    private string[] lines;
    private int index;
    private bool talking;
    public bool finished;
    private string prompt;

    public string Prompt
    {
        get { return prompt;}
        set { prompt = value; }
    }

    public bool canInteract => !finished;

    private void Start()
    {
        if (Die)
        {
            prompt = TranslateScript.Nothing();
        }
        else
        {
            prompt = TranslateScript.Talk();
        }
    }

    public void Interact()
    {
        if (!talking)
        {
            StartDialogue();
            return;
        }

        if (dialogueBox.IsTyping)
        {
            dialogueBox.Skip();
            return;
        }

        if (index < lines.Length)
        {
            ShowNextLine();
            return;
        }

        EndDialogue();
    }

    private void StartDialogue()
    {
        if (Die)
        {
            lines = TranslateScript.WifeDie();
        }
        else
        {
            lines = isFinal ? TranslateScript.WifeFinalInvite() : TranslateScript.WifeInvite();
        }

        index = 0;
        talking = true;

        SetPlayerControls(false);
        dialogueBox.Open();

        ShowNextLine();
    }

    private void ShowNextLine()
    {
        dialogueBox.ShowSpeech(lines[index]);
        index++;
    }

    private void EndDialogue()
    {
        talking = false;
        finished = true;

        dialogueBox.Close();
        SetPlayerControls(true);

        onDialogueEnd?.Invoke();
    }

    private void SetPlayerControls(bool enabled)
    {
        playerMove.enabled = enabled;
        playerLook.enabled = enabled;
    }
}