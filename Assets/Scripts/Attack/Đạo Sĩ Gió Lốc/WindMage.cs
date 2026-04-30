using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class WindMage : MonoBehaviour
{
    [Header("Detection")]
    public BoxCollider detectBox;

    [Header("Animator (Character Model)")]
    public Animator characterAnimator;   // Kéo model có Animator vào đây

    [Header("Tornado Prefab (INACTIVE)")]
    public GameObject tornadoPrefab;

    [Header("Global Percent")]
    public GlobalPercentManager percentManager;

    [Header("Base Stats")]
    public int baseDamage = 100;
    public float baseCritChance = 5f;
    public float baseTickInterval = 0.5f;
    public int baseTornadoCount = 1;
    public float baseDuration = 10f;
    public float baseMoveSpeed = 20f;
    public float baseCooldown = 25f;

    [Header("UI")]
    public Slider cooldownSlider;

    [HideInInspector] public int bonusDamage = 0;
    [HideInInspector] public float bonusCritChance = 0f;
    [HideInInspector] public int bonusTornadoCount = 0;
    [HideInInspector] public float bonusDuration = 0f;
    [HideInInspector] public float bonusMoveSpeed = 0f;
    [HideInInspector] public float bonusCooldown = 0f;

    bool isBusy = false;
    List<GameObject> activeTornadoes = new List<GameObject>();
    List<Transform> enemiesInRange = new List<Transform>();

    void Awake()
    {
        detectBox.isTrigger = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        if (characterAnimator == null)
            characterAnimator = GetComponentInChildren<Animator>();

        if (characterAnimator != null && characterAnimator.speed == 0f)
            characterAnimator.speed = 1f;
    }

    int GetFinalDamage()
    {
        float dmg = baseDamage + bonusDamage;

        if (percentManager != null)
        {
            float global = percentManager.GetPercent();
            dmg *= (1 + global / 100f);
        }

        return Mathf.RoundToInt(dmg);
    }

    void Update()
    {
        CleanupEnemies();

        if (!isBusy && enemiesInRange.Count > 0)
            StartCoroutine(SkillLoop());
    }

    IEnumerator SkillLoop()
    {
        isBusy = true;

        // 🔥 PLAY ONE SHOT CAST ANIMATION
        if (characterAnimator != null)
            characterAnimator.SetTrigger("Attack");
        // nếu bạn có animation riêng thì đổi thành "Skill"

        yield return StartCoroutine(SpawnTornadoes());
        yield return new WaitForSeconds(baseDuration + bonusDuration);
        yield return StartCoroutine(Cooldown());

        isBusy = false;
    }

    IEnumerator SpawnTornadoes()
    {
        int count = Mathf.Max(1, baseTornadoCount + bonusTornadoCount);
        float duration = baseDuration + bonusDuration;
        int finalDamage = GetFinalDamage();

        activeTornadoes.Clear();

        List<Transform> targets = new List<Transform>(enemiesInRange);

        for (int i = 0; i < count && targets.Count > 0; i++)
        {
            Transform enemy = targets[Random.Range(0, targets.Count)];
            targets.Remove(enemy);

            GameObject tor = Instantiate(tornadoPrefab, enemy.position, Quaternion.identity);
            tor.SetActive(false);

            Tornado t = tor.GetComponent<Tornado>();
            t.Setup(
                finalDamage,
                baseCritChance + bonusCritChance,
                baseTickInterval,
                baseMoveSpeed + bonusMoveSpeed,
                duration
            );

            tor.SetActive(true);
            activeTornadoes.Add(tor);
        }

        yield return null;
    }

    IEnumerator Cooldown()
    {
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
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") && !enemiesInRange.Contains(other.transform))
            enemiesInRange.Add(other.transform);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
            enemiesInRange.Remove(other.transform);
    }

    void CleanupEnemies()
    {
        enemiesInRange.RemoveAll(e => e == null);
    }
}