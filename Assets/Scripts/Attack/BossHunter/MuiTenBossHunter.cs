using UnityEngine;


public class MuiTenBossHunter : MonoBehaviour
{
    private Transform target;
    private int damage;
    private float critChance;
    private float speed;
    private float lifeTime;

    private float timer;
    private Vector3 direction;

    private Rigidbody rb;
    private Collider col;
    private bool hasHit = false;

    public void Setup(
        Transform target,
        int damage,
        float critChance,
        float speed,
        float lifeTime
    )
    {
        this.target = target;
        this.damage = damage;
        this.critChance = critChance;
        this.speed = speed;
        this.lifeTime = lifeTime;

        if (target != null)
            direction = (target.position - transform.position).normalized;
        else
            direction = transform.forward;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        col = GetComponent<Collider>();
        if (col == null)
        {
            col = gameObject.AddComponent<SphereCollider>();
            (col as SphereCollider).radius = 0.1f;
        }

        col.isTrigger = true;
    }

    private void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;
        if (timer >= lifeTime)
        {
            Destroy(gameObject);
            return;
        }

        if (target != null)
            direction = (target.position - transform.position).normalized;

        Vector3 nextPos = rb.position + direction * speed * Time.fixedDeltaTime;
        rb.MovePosition(nextPos);

        if (direction != Vector3.zero)
            rb.rotation = Quaternion.LookRotation(direction);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;

        // If we hit the ground, destroy immediately
        if (other.CompareTag("Ground"))
        {
            hasHit = true;
            if (col != null) col.enabled = false;
            Destroy(gameObject);
            return;
        }

        EnemyStats enemy = other.GetComponentInParent<EnemyStats>();
        if (enemy == null) return;

        hasHit = true;

        if (col != null)
            col.enabled = false;

        int finalDamage = damage;

        // Nếu là Boss -> x4 damage
        if (other.CompareTag("Boss"))
            finalDamage *= 4;

        bool isCrit = Random.value <= critChance / 100f;

        if (isCrit)
            enemy.TakeCritDamage(finalDamage * 2);
        else
            enemy.TakeDamage(finalDamage);

        Destroy(gameObject);
    }

    // Fallback for non-trigger collisions (in case collider isn't a trigger)
    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;

        if (collision.collider != null && collision.collider.CompareTag("Ground"))
        {
            hasHit = true;
            if (col != null) col.enabled = false;
            Destroy(gameObject);
            return;
        }

        var enemy = collision.collider != null ? collision.collider.GetComponentInParent<EnemyStats>() : null;
        if (enemy == null) return;

        hasHit = true;
        if (col != null) col.enabled = false;

        int finalDamage = damage;
        if (collision.collider.CompareTag("Boss"))
            finalDamage *= 4;

        bool isCrit = Random.value <= critChance / 100f;

        if (isCrit)
            enemy.TakeCritDamage(finalDamage * 2);
        else
            enemy.TakeDamage(finalDamage);

        Destroy(gameObject);
    }
}