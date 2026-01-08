using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 15f;
    public float lifetime = 3f;

    private Rigidbody rb;

    // Damage data
    private float normalDamage;
    private float critChance;       // %
    private float critMultiplier;
    private float lifestealPercent;

    private PlayerStats player;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // ============================================================
    // SETUP TỪ PLAYER SHOOTING
    // ============================================================
    public void Setup(float dmg, float critChance, float critMultiplier, float lifestealPercent, Vector3 dir)
    {
        this.normalDamage = dmg;
        this.critChance = critChance;
        this.critMultiplier = critMultiplier;
        this.lifestealPercent = lifestealPercent;

        player = FindAnyObjectByType<PlayerStats>();

        rb.linearVelocity = dir * speed;
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // ============================================================
    // VA CHẠM
    // ============================================================
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;

        EnemyStats enemy = other.GetComponentInParent<EnemyStats>();
        if (enemy == null) return;

        bool isCrit = Random.value <= (critChance / 100f);

        float finalDamage = normalDamage;
        if (isCrit)
            finalDamage *= critMultiplier;

        // Áp damage đúng loại
        if (isCrit)
            enemy.TakeCritDamage(finalDamage);
        else
            enemy.TakeDamage(finalDamage);

        // Lifesteal
        if (lifestealPercent > 0 && player != null)
        {
            float heal = finalDamage * (lifestealPercent / 100f);
            player.Heal(heal);
        }

        Destroy(gameObject);
    }
}
