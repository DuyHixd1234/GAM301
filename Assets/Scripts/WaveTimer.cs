using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WaveTimer : MonoBehaviour
{
    [Header("Slider Progress")]
    public Slider spawnSlider;
    public TMP_Text percentText;

    [Header("Game Time")]
    public TMP_Text timeText;   // hiển thị 00:00
    float gameStartTime;

    [Header("Spawn Points")]
    public List<Transform> spawnPoints;

    [Header("Enemy Lists By Phase")]
    public List<GameObject> phase1Enemies;
    public List<GameObject> phase2Enemies;
    public List<GameObject> phase3Enemies;
    public List<GameObject> phase4Enemies;

    [Header("Bosses")]
    public GameObject boss1;
    public GameObject boss2;
    public GameObject boss3;
    public GameObject boss4;

    [Header("Win Panel")]
    public GameObject winPanel;

    [Header("Spawn Control")]
    public int maxAlive = 25;
    public int minPerPercent = 2;
    public int maxPerPercent = 6;
    public bool instantiateSetsActive = true;

    int currentPercent = 0;
    bool spawningFinished = false;

    // track boss spawns so each boss spawns only once
    private bool boss1Spawned = false;
    private bool boss2Spawned = false;
    private bool boss3Spawned = false;
    private bool boss4Spawned = false;

    void Start()
    {
        gameStartTime = Time.time;

        if (spawnSlider != null)
        {
            spawnSlider.minValue = 0;
            spawnSlider.maxValue = 100;
            spawnSlider.value = 0;
        }

        if (percentText != null)
            percentText.text = "0%";

        if (winPanel != null)
            winPanel.SetActive(false);

        StartCoroutine(SpawnByPercentRoutine());
    }

    void Update()
    {
        UpdateGameTimeUI();
    }

    void UpdateGameTimeUI()
    {
        if (timeText == null) return;

        float elapsed = Time.time - gameStartTime;
        int minutes = Mathf.FloorToInt(elapsed / 60f);
        int seconds = Mathf.FloorToInt(elapsed % 60f);

        timeText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    IEnumerator SpawnByPercentRoutine()
    {
        while (currentPercent < 100)
        {
            // quyết định số spawn cần cho 1%
            int spawnAmount = Random.Range(minPerPercent, maxPerPercent + 1);
            int spawnedCount = 0;

            while (spawnedCount < spawnAmount)
            {
                // chờ nếu đang full
                while (GetAliveEnemyCount() >= maxAlive)
                    yield return new WaitForSeconds(0.5f);

                SpawnFromList(GetEnemyListByPercent());
                spawnedCount++;

                // delay phụ thuộc thời gian game
                yield return new WaitForSeconds(GetSpawnDelayByTime());
            }

            // khi spawn đủ mới tăng %
            currentPercent++;
            if (spawnSlider != null)
                spawnSlider.value = currentPercent;

            UpdatePercentText();
            CheckBossSpawn();
        }

        spawningFinished = true;
        StartCoroutine(CheckWinCondition());
    }

    float GetSpawnDelayByTime()
    {
        float elapsed = Time.time - gameStartTime;

        if (elapsed < 30f)
            return 1f;              // 0–30s: 1 con / giây

        if (elapsed < 60f)
            return 0.7f;            // 30–60s

        if (elapsed < 120f)
            return 0.4f;            // 1–2 phút

        if (elapsed < 180f)
            return 0.25f;           // 2–3 phút

        return 0.15f;               // >3 phút
    }

    List<GameObject> GetEnemyListByPercent()
    {
        if (currentPercent <= 25) return phase1Enemies;
        if (currentPercent <= 50) return phase2Enemies;
        if (currentPercent <= 75) return phase3Enemies;
        return phase4Enemies;
    }

    void SpawnFromList(List<GameObject> list)
    {
        if (list == null || list.Count == 0 || spawnPoints == null || spawnPoints.Count == 0)
            return;

        GameObject prefab = list[Random.Range(0, list.Count)];
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Count)];

        // lệch vị trí spawn để tự nhiên hơn
        Vector3 offset = new Vector3(
            Random.Range(-0.6f, 0.6f),
            0f,
            Random.Range(-0.6f, 0.6f));

        GameObject clone = Instantiate(prefab, point.position + offset, Quaternion.identity);

        if (instantiateSetsActive && clone != null && !clone.activeSelf)
            clone.SetActive(true);
    }

    void CheckBossSpawn()
    {
        // Use >= checks and spawned flags so bosses fire once even if percent increments skip or timing oddities occur.
        if (!boss1Spawned && currentPercent >= 25 && boss1 != null)
        {
            SpawnBoss(boss1);
            boss1Spawned = true;
        }
        if (!boss2Spawned && currentPercent >= 50 && boss2 != null)
        {
            SpawnBoss(boss2);
            boss2Spawned = true;
        }
        if (!boss3Spawned && currentPercent >= 75 && boss3 != null)
        {
            SpawnBoss(boss3);
            boss3Spawned = true;
        }
        if (!boss4Spawned && currentPercent >= 100 && boss4 != null)
        {
            SpawnBoss(boss4);
            boss4Spawned = true;
        }
    }

    void SpawnBoss(GameObject boss)
    {
        if (spawnPoints == null || spawnPoints.Count == 0)
        {
            Debug.LogWarning("WaveTimer: No spawn points assigned — cannot spawn boss.");
            return;
        }

        Transform point = spawnPoints[Random.Range(0, spawnPoints.Count)];
        GameObject clone = Instantiate(boss, point.position, Quaternion.identity);

        // Respect instantiateSetsActive like enemy spawns
        if (instantiateSetsActive && clone != null && !clone.activeSelf)
            clone.SetActive(true);
    }

    int GetAliveEnemyCount()
    {
        return GameObject.FindGameObjectsWithTag("Enemy").Length;
    }

    void UpdatePercentText()
    {
        if (percentText != null)
            percentText.text = currentPercent + "%";
    }

    IEnumerator CheckWinCondition()
    {
        while (GetAliveEnemyCount() > 0)
            yield return new WaitForSeconds(1f);

        yield return new WaitForSeconds(3f);

        if (winPanel != null)
            winPanel.SetActive(true);
    }
}