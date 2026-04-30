using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 15f;
    public float lifetime = 3f;

    private Rigidbody rb;

    // Damage data
    private float normalDamage;
    private float critChance;
    private float critMultiplier;
    private float lifestealPercent;

    private PlayerStats player;

    private float lifeTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // ============================================================
    // RESET KHI ĐƯỢC LẤY TỪ POOL
    // ============================================================
    private void OnEnable()
    {
        lifeTimer = 0f;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    private void Update()
    {
        lifeTimer += Time.deltaTime;

        if (lifeTimer >= lifetime)
        {
            gameObject.SetActive(false);
        }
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

        if (player == null)
            player = FindAnyObjectByType<PlayerStats>();

        rb.linearVelocity = dir * speed;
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

        // Không Destroy nữa → trả về pool
        gameObject.SetActive(false);
    }
}