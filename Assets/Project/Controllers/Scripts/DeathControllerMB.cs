using System.Collections;
using UnityEngine;

public class DeathControllerMB : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private CharacterController player;
    [SerializeField] private PlayerMoveMB playerMove;
    [SerializeField] private PlayerLookMB playerLook;
    [SerializeField] private Transform checkpoint;
    [SerializeField] private WifeMB wife;

    [Header("Monster")]
    [SerializeField] private GameObject monster;

    [Header("Controllers")]
    [SerializeField] private GameObject[] controllers;
    [SerializeField] private GameObject Furniture;

    [Header("Death Screen")]
    [SerializeField] private GameObject blackScreen;
    [SerializeField] private float blackScreenTime = 2f;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip backSound;

    private GameObject[] backups;
    private Vector3 monsterStartPosition;
    private Quaternion monsterStartRotation;
    private bool dying;

    private void Awake()
    {
        monsterStartPosition = monster.transform.position;
        monsterStartRotation = monster.transform.rotation;

        backups = new GameObject[controllers.Length];

        for (int i = 0; i < controllers.Length; i++)
            backups[i] = CreateBackup(controllers[i]);

        if (blackScreen != null) blackScreen.SetActive(false);
    }

    private GameObject CreateBackup(GameObject original)
    {
        bool wasActive = original.activeSelf;
        original.SetActive(false);

        GameObject backup = Instantiate(original, original.transform.parent);
        backup.name = original.name;

        original.SetActive(wasActive);
        return backup;
    }

    public void Die()
    {
        if (dying) return;

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        dying = true;

        playerMove.enabled = false;
        playerLook.enabled = false;

        AudioManagerMB.Instance.StopMusic();
        AudioManagerMB.Instance.PlayMusic(deathSound);

        if (blackScreen != null) blackScreen.SetActive(true);

        monster.SetActive(false);
        monster.transform.SetPositionAndRotation(monsterStartPosition, monsterStartRotation);

        player.enabled = false;
        player.transform.SetPositionAndRotation(checkpoint.position, checkpoint.rotation);
        player.enabled = true;

        RestoreControllers();

        yield return new WaitForSeconds(blackScreenTime);
        AudioManagerMB.Instance.PlayMusic(backSound);

        if (blackScreen != null) blackScreen.SetActive(false);

        playerMove.enabled = true;
        playerLook.enabled = true;

        dying = false;
        wife.finished = false;
    }

    private void RestoreControllers()
    {
        for (int i = 0; i < controllers.Length; i++)
        {
            if (controllers[i] != null) continue;

            controllers[i] = backups[i];
            controllers[i].SetActive(true);

            backups[i] = CreateBackup(controllers[i]);
        }

        Furniture.SetActive(false);
    }
}
