using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SphereCollider))]
public class SungCoi : MonoBehaviour
{
    [Header("Base Stats")]
    public int baseDamage = 100;
    public int baseCooldownTime = 10;
    public float baseCritChance = 0f;
    public Vector3 baseRangeScale = Vector3.one;

    [Header("Global Percent")]
    public GlobalPercentManager percentManager; // 👈 THÊM

    [Header("Fire")]
    public int baseShots = 1;
    public Transform spawnPoint;
    public GameObject danSungCoiSource;
    public float delayBetweenShots = 0.5f;

    [Header("Cooldown UI")]
    public Slider cooldownSlider;

    [Header("Exclusion Zone")]
    public SphereCollider exclusionZoneCollider;

    [HideInInspector] public int extraShots = 0;
    [HideInInspector] public int damageBonusPercent = 0;
    [HideInInspector] public int cooldownBonusPercent = 0;
    [HideInInspector] public float critBonusPercent = 0f;
    [HideInInspector] public int rangeBonusPercent = 0;

    private bool isCooldown;
    private bool isFiring;
    private List<Transform> enemiesInRange = new();

    private void Update()
    {
        Transform target = GetValidTarget();

        if (target != null && !isCooldown && !isFiring)
            StartCoroutine(FireSequence(target));
    }

    private Transform GetValidTarget()
    {
        enemiesInRange.RemoveAll(e => e == null);

        foreach (Transform enemy in enemiesInRange)
        {
            if (enemy == null) continue;

            if (IsInsideExclusionZone(enemy.position))
                continue;

            return enemy;
        }

        return null;
    }

    private bool IsInsideExclusionZone(Vector3 pos)
    {
        if (exclusionZoneCollider == null) return false;

        float dist = Vector3.Distance(exclusionZoneCollider.transform.position, pos);
        return dist <= exclusionZoneCollider.radius * exclusionZoneCollider.transform.lossyScale.x;
    }

    private IEnumerator FireSequence(Transform initialTarget)
    {
        isFiring = true;

        int totalShots = Mathf.Max(1, baseShots + extraShots);

        for (int i = 0; i < totalShots; i++)
        {
            Transform target = GetValidTarget();

            if (target == null)
                break;

            SpawnDan(target);

            yield return new WaitForSeconds(delayBetweenShots);
        }

        isFiring = false;
        StartCoroutine(Cooldown());
    }

    private void SpawnDan(Transform target)
    {
        GameObject dan = Instantiate(danSungCoiSource);
        dan.transform.position = spawnPoint.position;
        dan.transform.rotation = Quaternion.identity;
        dan.SetActive(false);

        // =============================
        // DAMAGE CALCULATION (ĐÚNG THỨ TỰ)
        // =============================

        // 1️⃣ Local bonus trước
        float damageAfterLocal = baseDamage * (1 + damageBonusPercent / 100f);

        // 2️⃣ Global percent nhân trên tổng sau upgrade
        float globalPercent = 0f;
        if (percentManager != null)
            globalPercent = percentManager.GetPercent();

        float finalDamageFloat = damageAfterLocal * (1 + globalPercent / 100f);

        int finalDamage = Mathf.RoundToInt(finalDamageFloat);

        float finalCrit = Mathf.Max(0f, baseCritChance + critBonusPercent);

        DanSungCoi danScript = dan.GetComponent<DanSungCoi>();
        if (danScript != null)
            danScript.Setup(target, finalDamage, finalCrit);

        dan.SetActive(true);
    }

    private IEnumerator Cooldown()
    {
        isCooldown = true;

        float cd = baseCooldownTime * (1 + cooldownBonusPercent / 100f);
        cd = Mathf.Max(1f, cd);

        float t = 0f;

        while (t < cd)
        {
            t += Time.deltaTime;
            if (cooldownSlider != null)
                cooldownSlider.value = t / cd;
            yield return null;
        }

        if (cooldownSlider != null)
            cooldownSlider.value = 0f;

        isCooldown = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;

        if (!enemiesInRange.Contains(other.transform))
            enemiesInRange.Add(other.transform);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;

        enemiesInRange.Remove(other.transform);
    }
}
