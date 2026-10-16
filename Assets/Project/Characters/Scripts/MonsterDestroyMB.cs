using UnityEngine;

public class MonsterDestroyMB : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
            Destroy(gameObject);
    }
}
