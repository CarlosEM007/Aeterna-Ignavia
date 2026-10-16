using UnityEngine;

public class HallTeleportControllerMB : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private Transform teleportPoint;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject sceneController;
    [SerializeField] private CharacterController cc;

    [Header("AudioClip")]
    [SerializeField] private AudioClip whispers;

    private int timesTeleport = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform != player) return;

        Vector3 deslocamento = teleportPoint.position - transform.position;

        cc.enabled = false;
        player.position += deslocamento;
        cc.enabled = true;

        timesTeleport++;

        if (timesTeleport == 3)
        {
            sceneController.SetActive(true);
            Destroy(gameObject);
        }
        else if(timesTeleport == 2)
        {
            AudioManagerMB.Instance.PlaySFX(whispers);
        }
    }
}
