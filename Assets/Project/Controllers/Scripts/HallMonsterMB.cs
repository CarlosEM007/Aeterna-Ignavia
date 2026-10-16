using UnityEngine;

public class HallMonsterMB : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private GameObject monster;
    [SerializeField] private GameObject destroyMonster;

    private bool IsCreated = false;

    private int timesPassed = 0;

    private void OnTriggerEnter(Collider other)
    {
        timesPassed += 1;
        if (IsCreated || timesPassed != 2) return;

        IsCreated = true;
        monster.SetActive(true);
        destroyMonster.SetActive(true);
    }
}
