using UnityEngine;

public class BossBulletFixed : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 5f;
    public float damageToPlayer = 10000f;

    private void Start()
    {
        Debug.Log($"[BOSS BULLET] Spawned at {transform.position}", this);

        // Hủy đạn sau lifeTime giây
        Invoke(nameof(DestroySelf), lifeTime);
    }

    private void Update()
    {
        // Bay thẳng theo forward
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[BOSS BULLET] Trigger with: {other.name}", this);

        // ❗ Chỉ xử lý nếu chạm Player
        if (other.CompareTag("Player"))
        {
            PlayerStats ps = other.GetComponent<PlayerStats>();
            if (ps != null)
            {
                ps.TakeDamage(damageToPlayer);
            }

            // ❗ KHÔNG destroy, viên đạn tiếp tục bay
        }

        // ❗ Nếu chạm cái khác → bỏ qua
    }

    // ❗ Không destroy khi collision
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"[BOSS BULLET] Collision with: {collision.gameObject.name}", this);
        // Không làm gì cả
    }

    private void DestroySelf()
    {
        Debug.Log("[BOSS BULLET] Lifetime ended → Destroy", this);
        Destroy(gameObject);
    }
}
