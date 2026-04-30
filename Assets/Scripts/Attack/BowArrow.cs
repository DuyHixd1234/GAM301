using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class BowArrow : MonoBehaviour
{
    [Header("Arc Move Settings")]
    public float speed = 10f;
    public float arcHeight = 2f;
    public float lifeTime = 5f;

    [Header("Detect / Damage")]
    public float hitRadius = 0.3f;

    [Header("Ground / Fire")]
    public GameObject firePrefab;
    public float fireLifeTime = 5f;
    public int fireDamagePerSecond = 10;

    private Vector3 startPos;
    private Vector3 origTargetPos;
    private Transform targetTransform;
    private float travelTime;
    private float timer;
    private Vector3 prevPos;
    private BowTower ownerTower;
    private HashSet<GameObject> damagedEnemies = new HashSet<GameObject>();

    public void SetupArc(Vector3 start, Transform target, float speed, float arcHeight, float lifeTime, BowTower owner)
    {
        startPos = start;
        targetTransform = target;
        origTargetPos = (target != null) ? target.position : start + transform.forward * 3f;
        this.speed = Mathf.Max(0.01f, speed);
        this.arcHeight = arcHeight;
        this.lifeTime = lifeTime;
        ownerTower = owner;

        transform.position = startPos;
        prevPos = startPos;
        timer = 0f;
        damagedEnemies.Clear();

        float initialDistance = Vector3.Distance(startPos, origTargetPos);
        float computed = initialDistance / this.speed;
        travelTime = Mathf.Clamp(computed, 0.02f, Mathf.Max(0.02f, this.lifeTime));

        if (ownerTower != null)
        {
            if (ownerTower.firePrefab != null) firePrefab = ownerTower.firePrefab;
            fireLifeTime = ownerTower.fireLifeTime;
            fireDamagePerSecond = ownerTower.fireDamagePerSecond;
        }
    }

    public void SetupArc(Vector3 start, Vector3 staticTargetPos, float speed, float arcHeight, float lifeTime, BowTower owner)
    {
        startPos = start;
        targetTransform = null;
        origTargetPos = staticTargetPos;
        this.speed = Mathf.Max(0.01f, speed);
        this.arcHeight = arcHeight;
        this.lifeTime = lifeTime;
        ownerTower = owner;

        transform.position = startPos;
        prevPos = startPos;
        timer = 0f;
        damagedEnemies.Clear();

        float initialDistance = Vector3.Distance(startPos, origTargetPos);
        float computed = initialDistance / this.speed;
        travelTime = Mathf.Clamp(computed, 0.02f, Mathf.Max(0.02f, this.lifeTime));

        if (ownerTower != null)
        {
            if (ownerTower.firePrefab != null) firePrefab = ownerTower.firePrefab;
            fireLifeTime = ownerTower.fireLifeTime;
            fireDamagePerSecond = ownerTower.fireDamagePerSecond;
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;

        Vector3 currentTargetPos = (targetTransform != null) ? targetTransform.position : origTargetPos;
        float t = (travelTime > 0f) ? Mathf.Clamp01(timer / travelTime) : 1f;

        Vector3 nextPos = Vector3.Lerp(startPos, currentTargetPos, t);
        nextPos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;

        // ===== TRÚNG ENEMY NHƯNG KHÔNG DESTROY =====
        Collider[] hits = Physics.OverlapSphere(nextPos, hitRadius);
        foreach (var col in hits)
        {
            if (!col.CompareTag("Enemy")) continue;
            EnemyStats enemy = col.GetComponentInParent<EnemyStats>();
            if (enemy == null) continue;
            if (damagedEnemies.Contains(enemy.gameObject)) continue;

            damagedEnemies.Add(enemy.gameObject);

            int dmg = (ownerTower != null) ? ownerTower.damage : 0;
            float crit = (ownerTower != null) ? ownerTower.critChance : 0f;
            bool isCrit = Random.value <= crit / 100f;

            if (isCrit) enemy.TakeCritDamage(dmg * 2);
            else enemy.TakeDamage(dmg);

            // ❌ KHÔNG gọi Impact ở đây nữa
        }

        // ===== CHẠM ĐẤT MỚI IMPACT =====
        Vector3 dir = nextPos - prevPos;
        float segDist = dir.magnitude;
        if (segDist > 0.0001f)
        {
            Ray ray = new Ray(prevPos, dir.normalized);
            if (Physics.Raycast(ray, out RaycastHit rhit, segDist + 0.01f))
            {
                if (rhit.collider != null && rhit.collider.CompareTag("Ground"))
                {
                    Impact(rhit.point);
                    return;
                }
            }
        }

        transform.position = nextPos;
        if (dir != Vector3.zero) transform.forward = dir.normalized;
        prevPos = nextPos;

        // vẫn giữ impact khi tới đích hoặc hết lifetime
        if (t >= 1f)
        {
            Impact(currentTargetPos);
            return;
        }

        if (timer >= lifeTime)
        {
            Impact(transform.position);
            return;
        }
    }

    private void Impact(Vector3 impactPoint)
    {
        if ((ownerTower != null && (ownerTower.defaultSpawnFireOnImpact || ownerTower.forceFireCount > 0))
            && firePrefab != null)
        {
            GameObject f = Instantiate(firePrefab, impactPoint, Quaternion.identity);

            // If the assigned fire prefab is saved inactive, make sure the spawned clone is activated
            if (!f.activeSelf) f.SetActive(true);

            FireZone fz = f.GetComponent<FireZone>();
            if (fz != null)
                fz.SetupFromTower(ownerTower);
        }

        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;

        EnemyStats enemy = other.GetComponentInParent<EnemyStats>();
        if (enemy == null) return;
        if (damagedEnemies.Contains(enemy.gameObject)) return;

        damagedEnemies.Add(enemy.gameObject);

        int dmg = (ownerTower != null) ? ownerTower.damage : 0;
        float crit = (ownerTower != null) ? ownerTower.critChance : 0f;
        bool isCrit = Random.value <= crit / 100f;

        if (isCrit) enemy.TakeCritDamage(dmg * 2);
        else enemy.TakeDamage(dmg);

        // ❌ không destroy
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}