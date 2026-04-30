using UnityEngine;

public class DanSungCoiDMG : MonoBehaviour
{
    [Header("Life Time")]
    public float lifeTime = 0.2f;

    [Header("Radius")]
    public float radius = 3f;

    private int damage;
    private float critChance;

    public void Setup(int damage, float critChance)
    {
        this.damage = damage;
        this.critChance = critChance;
    }

    private void Start()
    {
        DealDamageOnce();
        Destroy(gameObject, lifeTime);
    }

    void DealDamageOnce()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider col in hits)
        {
            if (!col.CompareTag("Enemy")) continue;

            EnemyStats enemy = col.GetComponentInParent<EnemyStats>();
            if (enemy == null) continue;

            bool isCrit = Random.value <= critChance / 100f;

            if (isCrit)
                enemy.TakeCritDamage(damage * 2);
            else
                enemy.TakeDamage(damage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
