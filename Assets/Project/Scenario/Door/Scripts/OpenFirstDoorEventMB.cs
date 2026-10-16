using UnityEngine;

public class OpenFirstDoorEventMB : MonoBehaviour
{
    [SerializeField] private OpenDoorMB door;
    [SerializeField] private CookieJarMB cookieJar;

    [Header("Audio Clip")]
    [SerializeField] private AudioClip knockDoor;

    private bool doorKnocked = false;

    private void OnEnable() => cookieJar.cookieTaked += UnlockDoor;
    private void OnDisable() => cookieJar.cookieTaked -= UnlockDoor;

    private void UnlockDoor()
    {
        if (doorKnocked) return;
        doorKnocked = true;

        AudioManagerMB.Instance.PlaySFX(knockDoor);
        door.Unlock();
    }
}
