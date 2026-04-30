using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerArcher : MonoBehaviour
{
    [HideInInspector] public float damageBonusPercent = 0f;

    [Header("Stats")]
    public int damage = 40;
    public float critChance = 5f;
    public float arrowSpeed = 18f;
    public float arrowLifeTime = 5f;
    public float cooldown = 2f;

    [Header("Global Percent")]
    public GlobalPercentManager percentManager;

    [Header("Animator (Character Model)")]
    public Animator characterAnimator;   // Kéo model có Animator vào đây

    [Header("Refs")]
    public Transform spawnPoint;
    public GameObject arrowSource;
    public SphereCollider detectRange;

    private List<Transform> enemiesInRange = new List<Transform>();
    private bool isCooldown = false;

    private void Awake()
    {
        detectRange.isTrigger = true;

        if (characterAnimator == null)
            characterAnimator = GetComponentInChildren<Animator>();

        if (characterAnimator != null && characterAnimator.speed == 0f)
            characterAnimator.speed = 1f;
    }

    private void Update()
    {
        CleanupEnemies();

        if (isCooldown) return;

        Transform target = GetNearestEnemy();
        if (target != null)
        {
            StartCoroutine(Fire(target));
        }
    }

    IEnumerator Fire(Transform target)
    {
        isCooldown = true;

        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(dir);

        // 🔥 PLAY ONE SHOT ATTACK
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Attack");

        Shoot(target);

        yield return new WaitForSeconds(cooldown);
        isCooldown = false;
    }

    void Shoot(Transform target)
    {
        GameObject arrow = Instantiate(arrowSource);

        arrow.transform.position = spawnPoint.position;
        arrow.transform.rotation = Quaternion.identity;

        arrow.SetActive(false);

        // =============================
        // DAMAGE CALCULATION
        // =============================

        float damageAfterLocal = damage * (1 + damageBonusPercent / 100f);

        float globalPercent = 0f;
        if (percentManager != null)
            globalPercent = percentManager.GetPercent();

        float finalDamageFloat = damageAfterLocal * (1 + globalPercent / 100f);
        int finalDamage = Mathf.RoundToInt(finalDamageFloat);

        MuiTen arrowScript = arrow.GetComponent<MuiTen>();
        if (arrowScript != null)
        {
            arrowScript.Setup(target, finalDamage, critChance, arrowSpeed, arrowLifeTime);
        }

        arrow.SetActive(true);
    }

    Transform GetNearestEnemy()
    {
        float minDist = float.MaxValue;
        Transform nearest = null;

        foreach (var e in enemiesInRange)
        {
            if (e == null) continue;

            float dist = Vector3.Distance(transform.position, e.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = e;
            }
        }
        return nearest;
    }

    void CleanupEnemies()
    {
        enemiesInRange.RemoveAll(e => e == null);
    }

    public void RegisterEnemy(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;

        if (!enemiesInRange.Contains(other.transform))
            enemiesInRange.Add(other.transform);
    }

    public void UnregisterEnemy(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;

        enemiesInRange.Remove(other.transform);
    }
}