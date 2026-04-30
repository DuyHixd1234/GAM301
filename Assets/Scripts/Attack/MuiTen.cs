using UnityEngine;



public class MuiTen : MonoBehaviour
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

    private TrailRenderer trail;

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

        trail = GetComponent<TrailRenderer>();
    }

    private void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;
        if (timer >= lifeTime)
        {
            DestroyArrow();
            return;
        }

        if (target != null)
        {
            direction = (target.position - transform.position).normalized;
        }

        Vector3 nextPos = rb.position + direction * speed * Time.fixedDeltaTime;
        rb.MovePosition(nextPos);

        if (direction != Vector3.zero)
            rb.rotation = Quaternion.LookRotation(direction);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;

        // If we hit the ground, destroy the arrow immediately
        if (other.CompareTag("Ground"))
        {
            hasHit = true;
            if (col != null)
                col.enabled = false;
            DestroyArrow();
            return;
        }

        EnemyStats enemy = other.GetComponentInParent<EnemyStats>();
        if (enemy == null) return;

        hasHit = true;

        if (col != null)
            col.enabled = false;

        bool isCrit = Random.value <= critChance / 100f;

        if (isCrit)
            enemy.TakeCritDamage(damage * 2);
        else
            enemy.TakeDamage(damage);

        DestroyArrow();
    }

    // Added as a fallback in case colliders change and OnCollisionEnter is used.
    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;

        // If we hit the ground (non-trigger collision), destroy as well
        if (collision.collider != null && collision.collider.CompareTag("Ground"))
        {
            hasHit = true;
            if (col != null)
                col.enabled = false;
            DestroyArrow();
            return;
        }

        // Attempt to damage enemy on collision as well
        var enemy = collision.collider != null ? collision.collider.GetComponentInParent<EnemyStats>() : null;
        if (enemy == null) return;

        hasHit = true;

        if (col != null)
            col.enabled = false;

        bool isCrit = Random.value <= critChance / 100f;

        if (isCrit)
            enemy.TakeCritDamage(damage * 2);
        else
            enemy.TakeDamage(damage);

        DestroyArrow();
    }

    private void DestroyArrow()
    {
        if (trail != null)
        {
            trail.transform.parent = null;
            trail.emitting = false;
            Destroy(trail.gameObject, trail.time);
        }

        Destroy(gameObject);
    }
}