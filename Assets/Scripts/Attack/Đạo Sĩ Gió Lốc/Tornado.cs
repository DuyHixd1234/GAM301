using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Tornado : MonoBehaviour
{
    int damage;
    float critChance;
    float tickInterval;
    float moveSpeed;
    float duration;

    float tickTimer;
    float retargetTimer;

    Transform currentTarget;
    List<Transform> enemiesInDamageRange = new List<Transform>();

    const float retargetInterval = 1.2f;   // bao lâu đổi mục tiêu 1 lần
    const float reachDistance = 1.5f;      // khoảng cách coi như đã tới

    public void Setup(int dmg, float crit, float tick, float speed, float dur)
    {
        damage = dmg;
        critChance = crit;
        tickInterval = tick;
        moveSpeed = speed;
        duration = dur;

        GetComponent<SphereCollider>().isTrigger = true;
        PickRandomTarget();

        Destroy(gameObject, duration);
    }

    void Update()
    {
        MoveLogic();
        TickDamage();
    }

    // ================= MOVE =================

    void MoveLogic()
    {
        retargetTimer += Time.deltaTime;

        if (currentTarget == null || retargetTimer >= retargetInterval ||
            Vector3.Distance(transform.position, currentTarget.position) < reachDistance)
        {
            PickRandomTarget();
            retargetTimer = 0f;
        }

        if (currentTarget == null) return;

        Vector3 dir = (currentTarget.position - transform.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;
    }

    void PickRandomTarget()
    {
        GameObject[] all = GameObject.FindGameObjectsWithTag("Enemy");
        if (all.Length == 0)
        {
            currentTarget = null;
            return;
        }

        currentTarget = all[Random.Range(0, all.Length)].transform;
    }

    // ================= DAMAGE =================

    void TickDamage()
    {
        tickTimer += Time.deltaTime;
        if (tickTimer < tickInterval) return;
        tickTimer = 0f;

        for (int i = enemiesInDamageRange.Count - 1; i >= 0; i--)
        {
            Transform e = enemiesInDamageRange[i];
            if (e == null)
            {
                enemiesInDamageRange.RemoveAt(i);
                continue;
            }

            EnemyStats en = e.GetComponentInParent<EnemyStats>();
            if (en == null) continue;

            bool crit = Random.value <= critChance / 100f;
            if (crit) en.TakeCritDamage(damage * 2);
            else en.TakeDamage(damage);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") && !enemiesInDamageRange.Contains(other.transform))
            enemiesInDamageRange.Add(other.transform);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
            enemiesInDamageRange.Remove(other.transform);
    }
}
