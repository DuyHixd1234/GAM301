using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EnemyCounterZone : MonoBehaviour
{
    [Header("Limits")]
    public int maxEnemies = 100;

    [Header("UI")]
    public TMP_Text totalCountText;
    public TMP_Text currentCountText;

    private HashSet<GameObject> aliveEnemies = new HashSet<GameObject>();
    private int totalSpawned = 0;

    private bool clearMode = false;   // 🔥 chế độ clear khi battle start

    public bool CanSpawn => aliveEnemies.Count < maxEnemies;

    void Update()
    {
        // 🔥 Nếu đang trong chế độ clear, liên tục destroy enemy trong vùng
        if (clearMode)
        {
            foreach (var enemy in new List<GameObject>(aliveEnemies))
            {
                if (enemy != null)
                    Destroy(enemy);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;

        if (!aliveEnemies.Contains(other.gameObject))
        {
            aliveEnemies.Add(other.gameObject);
            totalSpawned++;

            // Hook để biết khi enemy bị destroy
            EnemyLifeHook hook = other.gameObject.AddComponent<EnemyLifeHook>();
            hook.zone = this;

            UpdateUI();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;

        if (aliveEnemies.Contains(other.gameObject))
        {
            aliveEnemies.Remove(other.gameObject);
            UpdateUI();
        }
    }

    public void OnEnemyDestroyed(GameObject enemy)
    {
        if (aliveEnemies.Contains(enemy))
        {
            aliveEnemies.Remove(enemy);
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        if (totalCountText != null)
            totalCountText.text = $"Total: {totalSpawned}";

        if (currentCountText != null)
        {
            string txt = $"Current: {aliveEnemies.Count}";
            if (aliveEnemies.Count >= maxEnemies) txt += " (Max)";
            currentCountText.text = txt;
        }
    }

    // 🔥 HÀM BẠN THIẾU — EnemySpawner cần gọi
    public void OnBattleStart()
    {
        clearMode = true;
        Debug.Log("[CounterZone] Clear mode ON → auto-destroy enemies inside zone");
    }
}

public class EnemyLifeHook : MonoBehaviour
{
    public EnemyCounterZone zone;

    void OnDestroy()
    {
        if (zone != null)
            zone.OnEnemyDestroyed(gameObject);
    }
}
