using UnityEngine;

public class MonsterStepMB : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip stepClip;
    [SerializeField] private AudioSource stepSource;

    [Header("Info")]
    [SerializeField] private float stepInterval = 1f;

    [Header("Variation")]
    [SerializeField] private float minPitch = 0.9f;
    [SerializeField] private float maxPitch = 1.1f;

    private float stepTimer;

    private void Update()
    {
        stepTimer += Time.deltaTime;

        if (stepTimer >= stepInterval)
        {
            PlayStep();
            stepTimer = 0f;
        }
    }

    private void PlayStep()
    {
        stepSource.pitch = Random.Range(minPitch, maxPitch);
        stepSource.PlayOneShot(stepClip);
    }
}
