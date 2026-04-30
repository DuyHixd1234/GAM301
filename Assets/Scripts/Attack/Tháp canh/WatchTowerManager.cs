using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WatchTowerManager : MonoBehaviour
{
    [HideInInspector] public float archerDamageBonusPercent = 0f;

    [Header("Tower Settings")]
    public GameObject watchTowerPrefab; // Prefab INACTIVE

    [Tooltip("BoxCollider dùng làm vùng cấm spawn (IsTrigger = true)")]
    public BoxCollider forbiddenZone;

    [Header("Base Stats")]
    public int baseTowerCount = 1;
    public float baseLifeDuration = 10f;
    public float baseCooldown = 30f;

    [Header("UI")]
    public Slider cooldownSlider;

    // ===== BONUS (UPGRADE) =====
    [HideInInspector] public int bonusTowerCount = 0;
    [HideInInspector] public float bonusLifeDuration = 0f;
    [HideInInspector] public float bonusCooldown = 0f;

    private List<GameObject> activeTowers = new List<GameObject>();
    private bool isCoolingDown = false;

    private void Start()
    {
        StartCoroutine(TowerLoop());
    }

    IEnumerator TowerLoop()
    {
        while (true)
        {
            yield return StartCoroutine(SpawnTowersPhase());
            yield return StartCoroutine(CooldownPhase());
        }
    }

    IEnumerator SpawnTowersPhase()
    {
        int towerCount = Mathf.Max(1, baseTowerCount + bonusTowerCount);
        float lifeTime = Mathf.Max(1f, baseLifeDuration + bonusLifeDuration);

        activeTowers.Clear();

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0)
            yield break;

        int spawnAttemptLimit = 20;

        for (int i = 0; i < towerCount; i++)
        {
            Vector3 spawnPos = Vector3.zero;
            bool validPosition = false;

            for (int attempt = 0; attempt < spawnAttemptLimit; attempt++)
            {
                GameObject randomEnemy = enemies[Random.Range(0, enemies.Length)];
                if (randomEnemy == null) continue;

                Vector3 enemyPos = randomEnemy.transform.position;

                // Giữ nguyên Y của prefab
                float fixedY = watchTowerPrefab.transform.position.y;

                // Chỉ lấy X và Z từ enemy
                spawnPos = new Vector3(enemyPos.x, fixedY, enemyPos.z);

                if (forbiddenZone == null || !IsInsideForbiddenZone(spawnPos))
                {
                    validPosition = true;
                    break;
                }
            }

            if (!validPosition)
                continue;

            // Spawn giữ nguyên rotation của prefab
            GameObject tower = Instantiate(
                watchTowerPrefab,
                spawnPos,
                watchTowerPrefab.transform.rotation
            );

            tower.SetActive(true);

            activeTowers.Add(tower);

            // Áp bonus damage
            TowerArcher[] archers = tower.GetComponentsInChildren<TowerArcher>();
            foreach (var archer in archers)
            {
                archer.damageBonusPercent += archerDamageBonusPercent;
            }

            Destroy(tower, lifeTime);
        }

        while (activeTowers.Exists(t => t != null))
            yield return null;
    }

    IEnumerator CooldownPhase()
    {
        isCoolingDown = true;

        float cd = Mathf.Max(1f, baseCooldown + bonusCooldown);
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

        isCoolingDown = false;
    }

    bool IsInsideForbiddenZone(Vector3 position)
    {
        if (forbiddenZone == null)
            return false;

        return forbiddenZone.bounds.Contains(position);
    }
}
