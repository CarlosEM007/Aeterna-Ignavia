using UnityEngine;

public class FallingTreeMB : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private Transform treePivot;

    [Header("Info")]
    [SerializeField] private float currentAngle = 0f;
    [SerializeField] private float fallSpeed = 0f;
    [SerializeField] private float fallTreeRotationX = 80f;

    [Header("Audio Clip")]
    [SerializeField] private AudioClip fallingTreeAudio;

    private bool fall = false;

    private void Update()
    {
        if (!fall) return;

        currentAngle = Mathf.MoveTowards(currentAngle, fallTreeRotationX, fallSpeed * Time.deltaTime);

        treePivot.localRotation = Quaternion.Euler(currentAngle, 0, 0);

        if (treePivot.localRotation.x == fallTreeRotationX) Destroy(gameObject);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (fall && !other.gameObject.CompareTag("Player")) return;

        fall = true;

        AudioManagerMB.Instance.PlaySFX(fallingTreeAudio, 1);
    }
}
