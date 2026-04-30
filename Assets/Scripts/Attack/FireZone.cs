using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireZone : MonoBehaviour
{
    public float lifeTime = 5f;
    public float radius = 2.5f;

    private BowTower ownerTower; // 👈 LƯU TOWER
    private HashSet<EnemyStats> enemies = new HashSet<EnemyStats>();

    public void SetupFromTower(BowTower tower)
    {
        ownerTower = tower;
        lifeTime = tower.fireLifeTime;
    }

    private void Start()
    {
        SphereCollider sc = gameObject.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = radius;

        StartCoroutine(DamageTick());
        Destroy(gameObject, lifeTime);
    }

    private IEnumerator DamageTick()
    {
        while (true)
        {
            int dmg = (ownerTower != null) ? ownerTower.damage : 0;

            foreach (var e in enemies)
            {
                if (e == null) continue;
                e.TakeDamage(dmg); // ❌ KHÔNG CRIT NỮA
            }

            yield return new WaitForSeconds(1f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;
        EnemyStats e = other.GetComponentInParent<EnemyStats>();
        if (e != null) enemies.Add(e);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;
        EnemyStats e = other.GetComponentInParent<EnemyStats>();
        if (e != null) enemies.Remove(e);
    }
}
