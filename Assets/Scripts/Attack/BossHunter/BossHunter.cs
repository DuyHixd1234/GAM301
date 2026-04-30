using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SphereCollider))]
public class BossHunter : MonoBehaviour
{
    [Header("Base Stats")]
    public int baseDamage = 50;
    public float baseCritChance = 0f;
    public float baseArrowSpeed = 15f;
    public float baseArrowLifeTime = 5f;

    [Header("Fire")]
    public int baseArrowCount = 1;
    public float delayBetweenShots = 0.2f;
    public Transform spawnPoint;
    public GameObject muiTenBossHunterSource;

    [Header("Cooldown")]
    public float baseCooldownTime = 3f;

    [Header("Cooldown UI")]
    public Slider cooldownSlider;

    [Header("Global Percent")]
    public GlobalPercentManager percentManager;

    [Header("Animator (Character Model)")]
    public Animator characterAnimator;   // Kéo model có Animator vào đây

    // ===== BONUS =====
    [HideInInspector] public int extraArrowCount = 0;
    [HideInInspector] public int damageBonusPercent = 0;
    [HideInInspector] public float critBonusPercent = 0f;
    [HideInInspector] public int cooldownBonusPercent = 0;

    private List<Transform> enemiesInRange = new List<Transform>();

    private bool isFiring = false;
    private bool isCooldown = false;

    private void Awake()
    {
        SphereCollider col = GetComponent<SphereCollider>();
        col.isTrigger = true;

        // Nếu quên kéo tay thì tự tìm trong con
        if (characterAnimator == null)
            characterAnimator = GetComponentInChildren<Animator>();

        // Bảo hiểm tránh speed = 0
        if (characterAnimator != null && characterAnimator.speed == 0f)
            characterAnimator.speed = 1f;
    }

    private void Update()
    {
        CleanupEnemyList();

        if (enemiesInRange.Count > 0 && !isFiring && !isCooldown)
        {
            StartCoroutine(FireSequence());
        }
    }

    private IEnumerator FireSequence()
    {
        isFiring = true;

        Transform target = GetPriorityTarget();
        if (target == null)
        {
            isFiring = false;
            yield break;
        }

        int totalArrows = Mathf.Max(1, baseArrowCount + extraArrowCount);

        for (int i = 0; i < totalArrows; i++)
        {
            if (target == null) break;

            // 🔥 PLAY ONE SHOT ATTACK
            if (characterAnimator != null)
                characterAnimator.SetTrigger("Attack");

            SpawnArrow(target);

            yield return new WaitForSeconds(delayBetweenShots);
        }

        isFiring = false;
        StartCoroutine(Cooldown());
    }

    private void SpawnArrow(Transform target)
    {
        GameObject arrow = Instantiate(muiTenBossHunterSource);
        arrow.transform.position = spawnPoint.position;
        arrow.transform.rotation = Quaternion.identity;
        arrow.SetActive(false);

        float damageAfterUpgrade = baseDamage * (1 + damageBonusPercent / 100f);

        float globalPercent = 0f;
        if (percentManager != null)
            globalPercent = percentManager.GetPercent();

        float finalDamageFloat = damageAfterUpgrade * (1 + globalPercent / 100f);
        int finalDamage = Mathf.RoundToInt(finalDamageFloat);

        float finalCrit = Mathf.Max(0f, baseCritChance + critBonusPercent);

        MuiTenBossHunter arrowScript = arrow.GetComponent<MuiTenBossHunter>();
        if (arrowScript != null)
        {
            arrowScript.Setup(
                target,
                finalDamage,
                finalCrit,
                baseArrowSpeed,
                baseArrowLifeTime
            );
        }

        arrow.SetActive(true);
    }

    private IEnumerator Cooldown()
    {
        isCooldown = true;

        float cd = baseCooldownTime * (1 + cooldownBonusPercent / 100f);
        cd = Mathf.Max(0.1f, cd);

        float timer = 0f;

        if (cooldownSlider != null)
            cooldownSlider.value = 0f;

        while (timer < cd)
        {
            timer += Time.deltaTime;

            if (cooldownSlider != null)
                cooldownSlider.value = timer / cd;

            yield return null;
        }

        if (cooldownSlider != null)
            cooldownSlider.value = 0f;

        isCooldown = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy") && !other.CompareTag("Boss")) return;

        if (!enemiesInRange.Contains(other.transform))
            enemiesInRange.Add(other.transform);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Enemy") && !other.CompareTag("Boss")) return;

        enemiesInRange.Remove(other.transform);
    }

    private Transform GetPriorityTarget()
    {
        Transform nearestBoss = null;
        float bossDist = float.MaxValue;

        Transform nearestEnemy = null;
        float enemyDist = float.MaxValue;

        foreach (Transform enemy in enemiesInRange)
        {
            if (enemy == null) continue;

            float dist = Vector3.Distance(transform.position, enemy.position);

            if (enemy.CompareTag("Boss"))
            {
                if (dist < bossDist)
                {
                    bossDist = dist;
                    nearestBoss = enemy;
                }
            }
            else
            {
                if (dist < enemyDist)
                {
                    enemyDist = dist;
                    nearestEnemy = enemy;
                }
            }
        }

        return nearestBoss != null ? nearestBoss : nearestEnemy;
    }

    private void CleanupEnemyList()
    {
        enemiesInRange.RemoveAll(e => e == null);
    }
}