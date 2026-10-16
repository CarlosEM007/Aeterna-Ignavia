using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLookMB : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference lookAction;

    [Header("Reference")]
    [SerializeField] private Transform playerCamera;

    [Header("Player Info")]
    [SerializeField] private PlayerInfoSO playerInfo;

    [Header("Forced Look")]
    [SerializeField] private float forcedLookSpeed = 5f;

    private float pitch;

    private Transform forcedTarget;
    private float forcedTimer;

    
    public void LookAt(Transform target, float duration)
    {
        forcedTarget = target;
        forcedTimer = duration;
    }

    private void OnEnable()
    {
        lookAction.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        lookAction.action.Disable();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (forcedTarget != null)
        {
            ForcedLook();
            return;
        }

        Look();
    }

    private void ForcedLook()
    {
        Vector3 direction = forcedTarget.position - playerCamera.position;
        Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z);

        // Corpo gira só no Y (para os lados), igual ao mouse faz
        if (flatDirection.sqrMagnitude > 0.001f)
        {
            Quaternion bodyTarget = Quaternion.LookRotation(flatDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, bodyTarget, forcedLookSpeed * Time.deltaTime);
        }

        // Câmera gira só no X (cima/baixo). Atualiza o 'pitch' para o mouse continuar daqui depois, sem tranco
        float targetPitch = -Mathf.Atan2(direction.y, flatDirection.magnitude) * Mathf.Rad2Deg;
        pitch = Mathf.Lerp(pitch, targetPitch, forcedLookSpeed * Time.deltaTime);
        pitch = Mathf.Clamp(pitch, -playerInfo.limitPitch, playerInfo.limitPitch);
        playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        forcedTimer -= Time.deltaTime;
        if (forcedTimer <= 0f)
            forcedTarget = null;
    }

    private void Look()
    {
        Vector2 delta = lookAction.action.ReadValue<Vector2>() * playerInfo.sensitivity;

        transform.Rotate(Vector3.up, delta.x);

        pitch -= delta.y;
        pitch = Mathf.Clamp(pitch, -playerInfo.limitPitch, playerInfo.limitPitch);
        playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
