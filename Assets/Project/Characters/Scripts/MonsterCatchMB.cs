using UnityEngine;

// Vai no monstro. Precisa de um Collider com Is Trigger e de um Rigidbody com Is Kinematic.
public class MonsterCatchMB : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private DeathControllerMB deathController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            deathController.Die();
    }
}
