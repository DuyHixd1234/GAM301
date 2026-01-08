using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    [Header("HP Settings")]
    public float baseMaxHP = 1000f;
    public float currentHP;
    public float maxHP;

    [Header("Combat Settings")]
    public float baseDamage = 50f;
    public float damage;

    [Header("Critical")]
    public float baseCritChance = 0f;
    public float critChance = 0f;
    public float critMultiplier = 2f;

    [Header("Lifesteal")]
    public float baseLifestealPercent = 0f;
    public float lifestealPercent;

    [Header("EXP")]
    public int currentEXP = 0;

    [Header("UI")]
    public Slider hpSlider;
    public TMP_Text hpText;

    [Header("Damage Popups (Thường)")]
    public TMP_Text[] dmgPopups;
    private int dmgIndex = 0;

    [Header("Critical Damage Popups")]
    public TMP_Text[] critDmgPopups;
    private int critIndex = 0;

    [Header("Heal Popups")]
    public TMP_Text[] healPopups;
    private int healIndex = 0;

    // ============================================================
    // Enemy Touch Damage (with cooldown)
    // ============================================================
    [Header("Enemy Attack Collision")]
    public float enemyTouchDamage = 10000f;
    public float touchDamageCooldown = 5f;
    private float nextTouchDamageTime = 0f;

    // ============================================================
    // Boss + Barrier
    // ============================================================
    [Header("Boss & Barrier System")]
    public Transform bossObject;
    public Transform barrierObject;
    public float bossBehindDistance = 10f;
    private bool bossWasActive = false;


    private void Start()
    {
        maxHP = baseMaxHP;
        currentHP = maxHP;
        damage = baseDamage;
        lifestealPercent = baseLifestealPercent;
        critChance = baseCritChance;

        UpdateHPUI();
    }

    private void Update()
    {
        CheckBossActivation();
    }

    // ============================================================
    // BOSS AUTO ACTIVATION CHECK
    // ============================================================
    private void CheckBossActivation()
    {
        if (!bossObject) return;

        bool active = bossObject.gameObject.activeSelf;

        if (!bossWasActive && active)
        {
            OnBossActivated();
            ActivateBarrierInstant();
        }

        bossWasActive = active;
    }

    public void OnBossActivated()
    {
        if (!bossObject) return;

        Vector3 behind = -transform.forward;
        Vector3 pos = transform.position + behind * bossBehindDistance;
        pos.y = bossObject.position.y;

        bossObject.position = pos;
    }

    public void ActivateBarrierInstant()
    {
        if (!barrierObject) return;

        Vector3 pos = transform.position;
        pos.y = barrierObject.position.y;

        barrierObject.position = pos;
        barrierObject.gameObject.SetActive(true);
    }

    // ============================================================
    // UI
    // ============================================================
    public void UpdateHPUI()
    {
        if (hpSlider)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }

        if (hpText)
            hpText.text = $"{Mathf.FloorToInt(currentHP)} / {Mathf.FloorToInt(maxHP)} HP";
    }

    // ============================================================
    // PLAYER DAMAGE
    // ============================================================
    public void TakeDamage(float dmg)
    {
        currentHP -= dmg;
        if (currentHP < 0) currentHP = 0;

        ShowDamagePopup(dmg);
        UpdateHPUI();
    }

    private void ShowDamagePopup(float dmg)
    {
        if (dmgPopups.Length == 0) return;

        TMP_Text popup = dmgPopups[dmgIndex];
        dmgIndex = (dmgIndex + 1) % dmgPopups.Length;

        popup.text = $"-{Mathf.FloorToInt(dmg)}";
        popup.gameObject.SetActive(true);
        StartCoroutine(HidePopupAfterDelay(popup));
    }

    // ============================================================
    // HEAL
    // ============================================================
    public void Heal(float amount)
    {
        currentHP += amount;
        if (currentHP > maxHP) currentHP = maxHP;

        ShowHealPopup(amount);
        UpdateHPUI();
    }

    private void ShowHealPopup(float val)
    {
        if (healPopups.Length == 0) return;

        TMP_Text popup = healPopups[healIndex];
        healIndex = (healIndex + 1) % healPopups.Length;

        popup.text = $"+{Mathf.FloorToInt(val)}";
        popup.gameObject.SetActive(true);
        StartCoroutine(HidePopupAfterDelay(popup));
    }

    // ============================================================
    // LEVEL-UP STATS (RE-ADDED FOR EXP SYSTEM)
    // ============================================================
    public void ApplyLevelStats(float bonusHP, float bonusDamage, float bonusLifestealPercent, float bonusCritChance)
    {
        float oldMax = maxHP;
        float lostHP = oldMax - currentHP;

        maxHP = baseMaxHP + bonusHP;
        damage = baseDamage + bonusDamage;
        lifestealPercent = baseLifestealPercent + bonusLifestealPercent;
        critChance = baseCritChance + bonusCritChance;

        currentHP = maxHP - lostHP;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        UpdateHPUI();
    }

    // ============================================================
    // PICKUPS (RE-ADDED)
    // ============================================================
    public void AddHP(float amount)
    {
        Heal(amount);
    }

    // ============================================================
    // CRITICAL DAMAGE
    // ============================================================
    public float GetAttackDamage(out bool isCrit)
    {
        isCrit = false;
        float dmg = damage;

        float roll = Random.Range(0f, 100f);
        if (roll < critChance)
        {
            isCrit = true;
            dmg *= critMultiplier;
        }
        return dmg;
    }

    public void ShowHitDamage(float dmg, bool isCrit)
    {
        if (isCrit) ShowCritHitPopup(dmg);
        else ShowNormalHitPopup(dmg);
    }

    private void ShowNormalHitPopup(float dmg)
    {
        TMP_Text popup = dmgPopups[dmgIndex];
        dmgIndex = (dmgIndex + 1) % dmgPopups.Length;

        popup.text = "-" + Mathf.FloorToInt(dmg);
        popup.gameObject.SetActive(true);
        StartCoroutine(HidePopupAfterDelay(popup));
    }

    private void ShowCritHitPopup(float dmg)
    {
        TMP_Text popup = critDmgPopups[critIndex];
        critIndex = (critIndex + 1) % critDmgPopups.Length;

        popup.text = "-" + Mathf.FloorToInt(dmg);
        popup.gameObject.SetActive(true);
        StartCoroutine(HidePopupAfterDelay(popup));
    }

    // ============================================================
    // DAMAGE POPUP VANISH
    // ============================================================
    private System.Collections.IEnumerator HidePopupAfterDelay(TMP_Text popup)
    {
        yield return new WaitForSeconds(2f);
        popup.gameObject.SetActive(false);
    }

    // ============================================================
    // ENEMY TOUCH DAMAGE (5-SECOND COOLDOWN)
    // ============================================================
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnemyAttack"))
            TryTouchDamage();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("EnemyAttack"))
            TryTouchDamage();
    }

    private void TryTouchDamage()
    {
        if (Time.time < nextTouchDamageTime) return;

        TakeDamage(enemyTouchDamage);
        nextTouchDamageTime = Time.time + touchDamageCooldown;
    }
}
