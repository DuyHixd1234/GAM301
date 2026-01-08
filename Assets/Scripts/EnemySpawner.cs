using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EnemySpawner : MonoBehaviour
{
    [Header("REFERENCES")]
    public WaveTimer waveTimer;
    public EnemyCounterZone counterZone;   // 🔥 SỬA TÊN CLASS TẠI ĐÂY
    public Slider timerSlider;

    [Header("Prefabs")]
    public GameObject enemyLv1;
    public GameObject enemyLv2;
    public GameObject enemyLv3;

    [Header("Spawn Settings")]
    public float minSpawnDelay = 5f;
    public float maxSpawnDelay = 10f;

    [Header("Spawn Radius")]
    public float radius = 10f;

    private bool spawning = true;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (spawning)
        {
            yield return new WaitForSeconds(Random.Range(minSpawnDelay, maxSpawnDelay));

            if (timerSlider != null && !timerSlider.gameObject.activeInHierarchy)
            {
                Debug.Log("[SPAWNER] Timer ended → stopping spawn.");
                yield break;
            }

            if (counterZone != null && !counterZone.CanSpawn)
            {
                Debug.Log("[SPAWNER] Cannot spawn → reached max enemies.");
                continue;
            }

            SpawnEnemyByPhase();
        }
    }

    void SpawnEnemyByPhase()
    {
        if (waveTimer == null) return;

        int phase = waveTimer.currentPhase;

        GameObject prefab = enemyLv1;

        if (phase == 2)
            prefab = (Random.value < 0.7f) ? enemyLv2 : enemyLv1;
        else if (phase == 3)
            prefab = (Random.value < 0.6f) ? enemyLv3 : enemyLv2;

        Vector3 pos = transform.position +
            new Vector3(Random.Range(-radius, radius), 0f, Random.Range(-radius, radius));

        GameObject newEnemy = Instantiate(prefab, pos, Quaternion.identity);

        Debug.Log("[SPAWNER] Spawned enemy → " + newEnemy.name);
    }

    public void OnBattleStart()
    {
        spawning = false;

        if (counterZone != null)
            counterZone.OnBattleStart();   // 🔥 HÀM NÀY SẼ CẦN ĐƯỢC THÊM Ở EnemyCounterZone
    }
}
