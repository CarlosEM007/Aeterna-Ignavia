using UnityEngine;

public class MonsterMB : MonoBehaviour
{
    [Header("Info")]
    [SerializeField] private float speed = 1f;

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        Vector3 pos = transform.position;
        pos.x += speed * Time.deltaTime;

        transform.position = pos;
    }
}
