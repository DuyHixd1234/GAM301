using UnityEngine;

public class EnemyHitBox : MonoBehaviour
{
    private EnemyStats enemy;

    private void Awake()
    {
        enemy = GetComponentInParent<EnemyStats>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerBullet"))
        {
            // PlayerBullet tự xử lý damage rồi → chỉ cần xoá viên đạn thôi
            Destroy(other.gameObject);
        }
    }
}
