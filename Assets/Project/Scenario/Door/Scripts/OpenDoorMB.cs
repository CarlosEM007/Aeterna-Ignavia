using UnityEngine;

public class OpenDoorMB : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private Transform doorHinge;

    [Header("Door info")]
    [SerializeField] private float doorSpeed = 90f;
    [SerializeField] private float doorOpenedRotationY = 90f;

    private string prompt = "";

    private bool unlocked = false;
    private bool opening = false;
    private float currentAngle = 0f;

    public string Prompt
    {
        get { return prompt; }
        set { prompt = value; }
    }

    // Só pode abrir depois de destrancada, e uma vez só
    public bool canInteract => unlocked && !opening;

    private void Update()
    {
        if (!opening) return;

        currentAngle = Mathf.MoveTowards(currentAngle, doorOpenedRotationY, doorSpeed * Time.deltaTime);

        doorHinge.localRotation = Quaternion.Euler(0, currentAngle, 0);
    }

    public void Interact()
    {
        opening = true;
        prompt = "";
    }

    public void Unlock()
    {
        unlocked = true;
        prompt = TranslateScript.OpenTheDoor();
    }
}
