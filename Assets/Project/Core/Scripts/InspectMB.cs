using UnityEngine;
using UnityEngine.Events;

// Objeto que, ao apertar E, mostra uma fala do player na caixa de diálogo.
// As falas ficam no Inspector, em inglês e em português.
public class InspectMB : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private DialogeBoxMB dialogueBox;
    [SerializeField] private PlayerMoveMB playerMove;
    [SerializeField] private PlayerLookMB playerLook;

    [Header("Prompt")]
    [SerializeField] private string promptEnglish = "Inspect";
    [SerializeField] private string promptPortuguese = "Examinar";

    [Header("Lines")]
    [SerializeField, TextArea] private string[] linesEnglish;
    [SerializeField, TextArea] private string[] linesPortuguese;

    [Header("Settings")]
    [SerializeField] private bool onlyOnce = false;

    [Header("Events")]
    [SerializeField] private UnityEvent onInspectEnd;

    private string[] lines;
    private int index;
    private bool talking;
    private bool finished;
    private string prompt;

    public string Prompt
    {
        get { return prompt; }
        set { prompt = value; }
    }

    public bool canInteract => !finished;

    private bool IsPortuguese => LanguageScript.gameLanguage == LanguageEnum.Portuguese;

    private void Awake()
    {
        prompt = IsPortuguese ? promptPortuguese : promptEnglish;
    }

    public void Interact()
    {
        if (!talking)
        {
            StartInspect();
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

        EndInspect();
    }

    private void StartInspect()
    {
        lines = IsPortuguese ? linesPortuguese : linesEnglish;

        if (lines == null || lines.Length == 0)
        {
            Debug.LogWarning($"{name}: InspectMB sem falas no Inspector.");
            return;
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

    private void EndInspect()
    {
        talking = false;

        // Se não for "só uma vez", o player pode examinar de novo
        if (onlyOnce) finished = true;

        dialogueBox.Close();
        SetPlayerControls(true);

        onInspectEnd?.Invoke();
    }

    private void SetPlayerControls(bool enabled)
    {
        playerMove.enabled = enabled;
        playerLook.enabled = enabled;
    }
}
