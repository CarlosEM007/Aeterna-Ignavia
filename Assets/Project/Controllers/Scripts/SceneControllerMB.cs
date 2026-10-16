using UnityEngine;

public class SceneControllerMB : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject[] SetInvisible;
    [SerializeField] private GameObject[] SetVisible;

    [Header("Scene Music")]
    [SerializeField] private AudioClip sceneMusic;
    [SerializeField] private AudioClip sceneSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        Trigger();
    }

    public void StartTrigger()
    {
        Trigger();
    }

    private void Trigger()
    {
        for (int i = 0; i < SetInvisible.Length; i++)
        {
            SetInvisible[i].SetActive(false);
        }

        for (int i = 0; i < SetVisible.Length; i++)
        {
            SetVisible[i].SetActive(true);
        }

        if (sceneMusic != null)
            AudioManagerMB.Instance.PlayMusic(sceneMusic);

        if (sceneSound != null)
            AudioManagerMB.Instance.PlaySFX(sceneSound, 2);

        Destroy(gameObject);
    }
}
