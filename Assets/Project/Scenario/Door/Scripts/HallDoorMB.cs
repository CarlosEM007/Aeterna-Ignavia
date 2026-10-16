using System.Collections;
using UnityEngine;

public class HallDoorMB : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private Transform doorHinge;

    [Header("Door info")]
    [SerializeField] private float doorSpeed = 90f;
    [SerializeField] private float doorOpenedRotationY = 90f;
    [SerializeField] private float waitAfterKnock = 2f;

    [Header("Audio")]
    [SerializeField] private AudioClip knockClip;
    [SerializeField] private AudioClip unlockClip;

    private DoorState state = DoorState.Closed;
    private float currentAngle = 0f;
    private string prompt;

    public string Prompt
    {
        get { return prompt; }
        set { prompt = value; }
    }

    public bool canInteract => state == DoorState.Closed || state == DoorState.Unlocked;

    private void Awake()
    {
        prompt = TranslateScript.KnockOnTheDoor();
    }

    private void Update()
    {
        if (state != DoorState.Opening) return;

        currentAngle = Mathf.MoveTowards(currentAngle, doorOpenedRotationY, doorSpeed * Time.deltaTime);

        doorHinge.localRotation = Quaternion.Euler(0, currentAngle, 0);
    }

    public void Interact()
    {
        switch (state)
        {
            case DoorState.Closed:
                StartCoroutine(Knock());
                break;

            case DoorState.Unlocked:
                state = DoorState.Opening;
                prompt = "";
                break;
        }
    }

    private IEnumerator Knock()
    {
        state = DoorState.Waiting;
        prompt = "";

        AudioManagerMB.Instance.PlaySFX(knockClip);

        yield return new WaitForSeconds(waitAfterKnock);

        AudioManagerMB.Instance.PlaySFX(unlockClip);

        state = DoorState.Unlocked;
        prompt = TranslateScript.OpenTheDoor();
    }
}
