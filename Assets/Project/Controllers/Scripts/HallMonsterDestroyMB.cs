 using UnityEngine;

public class HallMonsterDestroyMB : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private GameObject monster;

    private void OnTriggerEnter(Collider other)
    {
        Destroy(monster);
    }
}
