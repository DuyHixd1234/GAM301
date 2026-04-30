using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SceneLevelSystem : MonoBehaviour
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

    [Header("Percent Bonus Per Level")]
    public float[] percentBonusPerLevel;

    [Header("UI")]
    public TMP_Text expText;
    public TMP_Text levelTextA;
    public TMP_Text levelTextB;

    [Header("Global Percent Target")]
    public GlobalPercentManager percentManager;

    private TMP_Text activeTMP;
    private TMP_Text inactiveTMP;

    private int queuedExp = 0;
    private bool routineRunning = false;
    private bool isLeveling = false;

    private const float STEP_DELAY = 0.02f;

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

        UpdateUI();
        UpdateLevelLabel();
    }

    public void AddEXP(int amount)
    {
        if (currentLevel >= maxLevel) return;

        queuedExp += amount;

        if (!routineRunning)
            StartCoroutine(ExpFlowRoutine());
    }

    private IEnumerator ExpFlowRoutine()
    {
        routineRunning = true;

        while (queuedExp > 0)
        {
            if (isLeveling)
            {
                yield return null;
                continue;
            }

            int step = Mathf.Max(1, expRequired / 100);
            int gain = Mathf.Min(step, queuedExp);

            queuedExp -= gain;
            currentEXP += gain;

            if (currentEXP >= expRequired)
            {
                int overflow = currentEXP - expRequired;
                currentEXP = expRequired;

                UpdateUI();

                DoLevelUp();

                yield return null;

                currentEXP = 0;
                currentEXP += overflow;
                currentEXP = Mathf.Clamp(currentEXP, 0, expRequired);

                UpdateUI();
            }
            else
            {
                UpdateUI();
            }

            yield return new WaitForSeconds(STEP_DELAY);
        }

        routineRunning = false;
    }

    private void DoLevelUp()
    {
        isLeveling = true;

        currentLevel++;

        int tableIndex = currentLevel - 2;

        if (expTable != null && tableIndex >= 0 && tableIndex < expTable.Length)
            expRequired = expTable[tableIndex];

        if (currentLevel >= maxLevel)
            currentLevel = maxLevel;

        ApplyPercentBonus();

        SwapTMP();
        UpdateLevelLabel();

        isLeveling = false;
    }

    private void ApplyPercentBonus()
    {
        if (percentManager == null) return;

        int idx = currentLevel - 1;

        float bonus = 0f;

        for (int i = 0; i <= idx && i < percentBonusPerLevel.Length; i++)
            bonus += percentBonusPerLevel[i];

        percentManager.currentPercent = bonus;
    }

    private void SwapTMP()
    {
        TMP_Text old = activeTMP;
        activeTMP = inactiveTMP;
        inactiveTMP = old;

        inactiveTMP.gameObject.SetActive(false);
        activeTMP.gameObject.SetActive(true);
    }

    private void UpdateLevelLabel()
    {
        if (!activeTMP) return;

        if (currentLevel >= maxLevel)
            activeTMP.text = "Lv Max";
        else
            activeTMP.text = $"Lv {currentLevel}";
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
