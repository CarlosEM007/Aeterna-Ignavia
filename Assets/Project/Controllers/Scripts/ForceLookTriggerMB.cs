using System.Collections;
using UnityEngine;

// Coloque num objeto com Collider (Is Trigger). Quando o player entra, ele olha para o alvo por X segundos.
public class ForceLookTriggerMB : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private PlayerLookMB playerLook;
    [SerializeField] private PlayerMoveMB playerMove;
    [SerializeField] private Transform lookTarget;

    [Header("Settings")]
    [SerializeField] private float duration = 2f;
    [SerializeField] private bool lockMovement = true;

    private bool triggered;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered || other.GetComponent<PlayerLookMB>() != playerLook) return;

        triggered = true;
        StartCoroutine(ForceLook());
    }

    private IEnumerator ForceLook()
    {
        playerLook.LookAt(lookTarget, duration);

        if (lockMovement) playerMove.enabled = false;

        yield return new WaitForSeconds(duration);

        if (lockMovement) playerMove.enabled = true;

        Destroy(gameObject);
    }
}
