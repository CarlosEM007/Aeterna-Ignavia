using System.Collections;
using UnityEngine;

public class SecondSceneControllerMB : MonoBehaviour
{
    [Header("Audio Clip")]
    [SerializeField] private AudioClip monsterSpawn;
    [SerializeField] private AudioClip monsterComing;
    [SerializeField] private AudioClip persecutionMusic;

    [Header("Reference")]
    [SerializeField] private PlayerLookMB playerLook;
    [SerializeField] private GameObject monster;
    [SerializeField] private GameObject furniture;
    [SerializeField] private GameObject invisibleBlock;
    [SerializeField] private Transform lookForce;

    public void StartPersection()
    {
        ForcePlayerLook();
        StartCoroutine(Persection());
        furniture.SetActive(true);
    } 

    private IEnumerator Persection()
    {
        AudioManagerMB.Instance.PlaySFX(monsterSpawn, 2);

        yield return new WaitForSeconds(2.5f);

        AudioManagerMB.Instance.PlaySFX(monsterComing, 1);

        yield return new WaitForSeconds(2f);

        monster.SetActive(true);

        AudioManagerMB.Instance.PlayMusic(persecutionMusic);

        yield return new WaitForSeconds(2.7f);

        invisibleBlock.SetActive(false);
    }

    private void ForcePlayerLook()
    {
        playerLook.LookAt(lookForce, 6f);
    }
}
