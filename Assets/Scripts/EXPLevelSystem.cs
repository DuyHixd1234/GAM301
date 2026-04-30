using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EXPLevelSystem : MonoBehaviour
{
    [Header("EXP Slider")]
    public Slider expSlider;

    [Header("Level Settings")]
    public int currentLevel = 1;
    public int maxLevel = 10;

    [Header("EXP / Level")]
    public int currentEXP = 0;
    public int expRequired = 3;
    public int[] expTable;

    [Header("BONUS (Cộng dồn)")]
    public float[] hpBonusPerLevel;
    public float[] damageBonusPerLevel;
    public float[] lifestealBonusPerLevel;
    public float[] critChanceBonusPerLevel;

    [Header("Percent Bonus Per Level (NEW)")]
    public float[] percentBonusPerLevel;

    [Header("Global Percent Target (NEW)")]
    public GlobalPercentManager percentManager;

    [Header("UI")]
    public TMP_Text expText;
    public TMP_Text levelTextA;
    public TMP_Text levelTextB;

    [Header("Player")]
    public PlayerStats player;

    private TMP_Text activeTMP;
    private TMP_Text inactiveTMP;

    private int pendingExp = 0;
    private bool expRoutineRunning = false;
    private bool levelUpAnimating = false;

    private const float PERCENT_STEP_TIME = 0.02f;

    private void Start()
    {
        currentLevel = 1;

        if (expTable != null && expTable.Length > 0)
            expRequired = expTable[0];

        if (expSlider)
        {
            expSlider.minValue = 0;
            expSlider.maxValue = expRequired;
            expSlider.value = currentEXP;
        }

        activeTMP = levelTextA;
        inactiveTMP = levelTextB;

        if (activeTMP) activeTMP.gameObject.SetActive(true);
        if (inactiveTMP) inactiveTMP.gameObject.SetActive(false);

        ApplyStatsToPlayer();
        ApplyPercentBonus(); // 👈 thêm
        UpdateUI();
        UpdateLevelLabel(false);
    }

    public void AddEXP(int amount)
    {
        if (currentLevel >= maxLevel) return;

        pendingExp += amount;

        if (!expRoutineRunning)
            StartCoroutine(ExpRoutine());
    }

    private IEnumerator ExpRoutine()
    {
        expRoutineRunning = true;

        while (pendingExp > 0)
        {
            if (levelUpAnimating)
            {
                yield return null;
                continue;
            }

            int stepExp = Mathf.Max(1, expRequired / 100);
            int gain = Mathf.Min(stepExp, pendingExp);

            pendingExp -= gain;
            currentEXP += gain;

            if (currentEXP >= expRequired)
            {
                int overflow = currentEXP - expRequired;
                currentEXP = expRequired;

                UpdateUI();

                LevelUp();

                yield return StartCoroutine(LevelUpAnimation());

                currentEXP = 0;
                UpdateUI();

                currentEXP += overflow;
                currentEXP = Mathf.Clamp(currentEXP, 0, expRequired);

                UpdateUI();
            }
            else
            {
                UpdateUI();
            }

            yield return new WaitForSeconds(PERCENT_STEP_TIME);
        }

        expRoutineRunning = false;
    }

    private IEnumerator LevelUpAnimation()
    {
        levelUpAnimating = true;

        SwapTMPImmediately();

        yield return null;

        levelUpAnimating = false;
    }

    private void LevelUp()
    {
        currentLevel++;

        int tableIndex = currentLevel - 2;

        if (expTable != null && tableIndex >= 0 && tableIndex < expTable.Length)
            expRequired = expTable[tableIndex];

        if (currentLevel >= maxLevel)
            currentLevel = maxLevel;

        ApplyStatsToPlayer();
        ApplyPercentBonus(); // 👈 thêm ở đây
    }

    private void SwapTMPImmediately()
    {
        TMP_Text old = activeTMP;
        activeTMP = inactiveTMP;
        inactiveTMP = old;

        inactiveTMP.gameObject.SetActive(false);
        activeTMP.gameObject.SetActive(true);

        UpdateLevelLabel(false);
    }

    private void UpdateLevelLabel(bool unused)
    {
        if (!activeTMP) return;

        if (currentLevel >= maxLevel)
            activeTMP.text = "Lv Max";
        else
            activeTMP.text = $"Lv {currentLevel}";
    }

    private void ApplyStatsToPlayer()
    {
        if (!player) return;

        int idx = currentLevel - 1;

        float hp = SumArray(hpBonusPerLevel, idx);
        float dmg = SumArray(damageBonusPerLevel, idx);
        float ls = SumArray(lifestealBonusPerLevel, idx);
        float cc = SumArray(critChanceBonusPerLevel, idx);

        player.ApplyLevelStats(hp, dmg, ls, cc);
        player.currentEXP = currentEXP;
    }

    // ============================
    // NEW: GLOBAL PERCENT SYSTEM
    // ============================
    private void ApplyPercentBonus()
    {
        if (percentManager == null) return;

        int idx = currentLevel - 1;

        float sum = 0f;
        for (int i = 0; i <= idx && i < percentBonusPerLevel.Length; i++)
            sum += percentBonusPerLevel[i];

        percentManager.currentPercent = sum;
    }

    private float SumArray(float[] arr, int index)
    {
        float sum = 0f;
        for (int i = 0; i <= index && i < arr.Length; i++)
            sum += arr[i];
        return sum;
    }

    private void UpdateUI()
    {
        if (expSlider)
        {
            expSlider.maxValue = expRequired;

            if (currentLevel >= maxLevel)
                expSlider.value = expSlider.maxValue;
            else
                expSlider.value = currentEXP;
        }

        if (expText)
        {
            if (currentLevel >= maxLevel)
                expText.text = "Max";
            else
                expText.text = $"{currentEXP} / {expRequired} EXP";
        }
    }
}
