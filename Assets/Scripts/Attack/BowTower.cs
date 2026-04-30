using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class BowTower : MonoBehaviour
{
    [Header("Stats")]
    public int baseDamage = 100;
    [HideInInspector] public int damage = 100;
    [Range(0f, 100f)] public float critChance = 0f;

    [Header("Global Percent")]
    public GlobalPercentManager percentManager;

    [Header("Projectile")]
    public GameObject arrowPrefab;
    public GameObject firePrefab;
    public Transform[] spawnPoints;
    public float sideAngleDeg = 10f;
    public float arrowSpeed = 10f;
    public float arrowLifeTime = 5f;
    public float arrowArcHeight = 2f;

    [Header("Fire")]
    public float fireLifeTime = 5f;
    public int fireDamagePerSecond = 20;

    [Header("Detection")]
    public DetectionZone detectionZone;

    [Header("Cooldown")]
    public float delayBetweenShots = 0.1f;
    public float cooldownTime = 2f;
    public Slider cooldownSlider;

    [Header("Fire Option")]
    public bool defaultSpawnFireOnImpact = false;
    [HideInInspector] public int forceFireCount = 0;

    [Header("Spawn fallback offsets")]
    public float lateralOffset = 0.5f;

    [Header("Decor Arrows (Visual Only)")]
    public GameObject decorArrow1;
    public GameObject decorArrow2;
    public GameObject decorArrow3;

    private Transform currentTarget;
    private bool isCooldown = false;
    private bool isFiring = false;

    private void Awake()
    {
        if (baseDamage <= 0)
            baseDamage = damage != 0 ? damage : 100;

        damage = baseDamage;

        if (detectionZone != null)
            detectionZone.tower = this;

        if (cooldownSlider != null)
        {
            cooldownSlider.minValue = 0f;
            cooldownSlider.maxValue = 1f;
            cooldownSlider.value = 0f;
        }

        SetAllDecorArrows(true);
    }

    private void Update()
    {
        if (currentTarget != null && !isCooldown && !isFiring)
            StartCoroutine(FireRoutine());
    }

    public void OnDetectionEnter(Transform enemyTransform)
    {
        if (enemyTransform == null) return;

        if (currentTarget == null)
        {
            currentTarget = enemyTransform;
            return;
        }

        float distCurrent = Vector3.Distance(transform.position, currentTarget.position);
        float distNew = Vector3.Distance(transform.position, enemyTransform.position);
        if (distNew < distCurrent)
            currentTarget = enemyTransform;
    }

    public void OnDetectionExit(Transform enemyTransform)
    {
        if (enemyTransform == currentTarget)
            currentTarget = null;
    }

    private IEnumerator FireRoutine()
    {
        if (currentTarget == null) yield break;

        isFiring = true;
        isCooldown = true;

        // 🔥 VỪA BẮN → TẮT 3 MŨI TRANG TRÍ
        SetAllDecorArrows(false);

        Vector3 spawnCenterPos, spawnLeftPos, spawnRightPos;

        if (spawnPoints != null && spawnPoints.Length >= 3)
        {
            spawnCenterPos = spawnPoints[0].position;
            spawnLeftPos = spawnPoints[1].position;
            spawnRightPos = spawnPoints[2].position;
        }
        else
        {
            Transform centerT = (spawnPoints != null && spawnPoints.Length > 0) ? spawnPoints[0] : transform;
            spawnCenterPos = centerT.position;
            Vector3 rightVec = centerT.right;
            spawnLeftPos = spawnCenterPos - rightVec * lateralOffset;
            spawnRightPos = spawnCenterPos + rightVec * lateralOffset;
        }

        if (currentTarget == null) goto END_VOLLEY;
        SpawnOneArrow(spawnCenterPos, currentTarget, 0f);
        yield return new WaitForSeconds(delayBetweenShots);

        if (currentTarget == null) goto END_VOLLEY;
        SpawnOneArrow(spawnLeftPos, currentTarget, -sideAngleDeg);
        yield return new WaitForSeconds(delayBetweenShots);

        if (currentTarget == null) goto END_VOLLEY;
        SpawnOneArrow(spawnRightPos, currentTarget, sideAngleDeg);

END_VOLLEY:
        isFiring = false;
        yield return StartCoroutine(CooldownRoutine());
    }

    private void SpawnOneArrow(Vector3 spawnPos, Transform target, float angleOffsetDeg)
    {
        if (arrowPrefab == null || target == null) return;

        GameObject clone = Instantiate(arrowPrefab, spawnPos, Quaternion.identity);
        BowArrow arrow = clone.GetComponent<BowArrow>();
        if (arrow == null)
        {
            Destroy(clone);
            return;
        }

        float finalDamageFloat = baseDamage;

        if (percentManager != null)
        {
            float globalPercent = percentManager.GetPercent();
            finalDamageFloat *= (1 + globalPercent / 100f);
        }

        damage = Mathf.RoundToInt(finalDamageFloat);

        if (Mathf.Abs(angleOffsetDeg) < 0.001f)
        {
            Vector3 aimDirCenter = (target.position - spawnPos).normalized;
            clone.transform.forward = aimDirCenter;
            arrow.SetupArc(spawnPos, target, arrowSpeed, arrowArcHeight, arrowLifeTime, this);
            if (!clone.activeSelf) clone.SetActive(true);
            return;
        }

        Vector3 toTarget = target.position - spawnPos;
        Vector3 toTargetXZ = new Vector3(toTarget.x, 0f, toTarget.z);
        float horizDist = Mathf.Max(0.1f, toTargetXZ.magnitude);

        Vector3 rotatedDir = Quaternion.AngleAxis(angleOffsetDeg, Vector3.up) * toTargetXZ.normalized;
        Vector3 modifiedTargetPos = spawnPos + rotatedDir * horizDist;
        modifiedTargetPos.y = target.position.y;

        clone.transform.forward = (modifiedTargetPos - spawnPos).normalized;
        arrow.SetupArc(spawnPos, modifiedTargetPos, arrowSpeed, arrowArcHeight, arrowLifeTime, this);

        if (!clone.activeSelf) clone.SetActive(true);
    }

    private IEnumerator CooldownRoutine()
    {
        float t = 0f;

        while (t < cooldownTime)
        {
            t += Time.deltaTime;

            float percent = Mathf.Clamp01(t / cooldownTime);

            if (cooldownSlider != null)
                cooldownSlider.value = percent;

            // 🔁 BẬT MŨI TRANG TRÍ THEO 25%
            if (percent >= 0.25f && decorArrow1 != null && !decorArrow1.activeSelf)
                decorArrow1.SetActive(true);

            if (percent >= 0.50f && decorArrow2 != null && !decorArrow2.activeSelf)
                decorArrow2.SetActive(true);

            if (percent >= 0.75f && decorArrow3 != null && !decorArrow3.activeSelf)
                decorArrow3.SetActive(true);

            yield return null;
        }

        if (cooldownSlider != null)
            cooldownSlider.value = 0f;

        isCooldown = false;
    }

    private void SetAllDecorArrows(bool state)
    {
        if (decorArrow1 != null) decorArrow1.SetActive(state);
        if (decorArrow2 != null) decorArrow2.SetActive(state);
        if (decorArrow3 != null) decorArrow3.SetActive(state);
    }
}