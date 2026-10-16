using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalDoorMB : MonoBehaviour, IInteractable
{
    private string prompt = TranslateScript.EscapeDoor();

    public string Prompt
    {
        get { return prompt; }
        set { prompt = value; }
    }

    public bool canInteract => true;

    public void Interact()
    {
        AudioManagerMB.Instance.StopMusic();
        SceneManager.LoadScene("End");
    }
}
