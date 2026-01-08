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
    public int currentEXP = 0;   // EXP logic hiện tại
    public int expRequired = 3;  // EXP cần cho level hiện tại

    public int[] expTable;

    [Header("BONUS (Cộng dồn)")]
    public float[] hpBonusPerLevel;
    public float[] damageBonusPerLevel;
    public float[] lifestealBonusPerLevel;
    public float[] critChanceBonusPerLevel;

    [Header("UI")]
    public TMP_Text expText;
    public TMP_Text levelTextA;
    public TMP_Text levelTextB;

    [Header("Player")]
    public PlayerStats player;

    private TMP_Text activeTMP;
    private TMP_Text inactiveTMP;

    // EXP chờ cộng (logic, đơn vị EXP)
    private int pendingExp = 0;

    // Cờ coroutine
    private bool expRoutineRunning = false;
    private bool levelUpAnimating = false;

    // Thời gian mỗi 1% slider
    private const float PERCENT_STEP_TIME = 0.02f;

    private void Start()
    {
        // Mặc định Lv1
        currentLevel = 1;

        // expRequired cho Lv1 -> Lv2 từ expTable[0]
        if (expTable != null && expTable.Length > 0)
            expRequired = expTable[0];

        if (expSlider)
        {
            expSlider.minValue = 0;
            expSlider.maxValue = expRequired;
            expSlider.value = currentEXP;
        }

        // TMP level
        activeTMP = levelTextA;
        inactiveTMP = levelTextB;

        if (activeTMP) activeTMP.gameObject.SetActive(true);
        if (inactiveTMP) inactiveTMP.gameObject.SetActive(false);

        ApplyStatsToPlayer();
        UpdateUI();                // hiển thị "0 / expRequired EXP"
        UpdateLevelLabel(false);   // luôn hiển thị "Lv 1" khi start
    }

    // ===========================================================
    // ADD EXP (smooth tăng dần theo %)
    // ===========================================================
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

            // Mỗi bước tăng theo 1% của thanh EXP
            // 1% ≈ expRequired / 100
            int stepExp = Mathf.Max(1, expRequired / 100); // luôn >=1
            int gain = Mathf.Min(stepExp, pendingExp);

            pendingExp -= gain;
            currentEXP += gain;

            // Check lên cấp
            if (currentEXP >= expRequired)
            {
                int overflow = currentEXP - expRequired;
                currentEXP = expRequired;

                // Đảm bảo thanh full với expRequired hiện tại (của level hiện tại)
                UpdateUI();

                // TĂNG LEVEL LOGIC TRƯỚC
                LevelUp(); // currentLevel++, đổi expRequired cho level mới, cộng stat

                // CHẠY ANIMATION (slider & TMP level) – trong lúc này thanh vẫn full 100%
                yield return StartCoroutine(LevelUpAnimation());

                // Sau animation, reset EXP cho level mới
                currentEXP = 0;
                UpdateUI(); // 0 / expRequired (mới)

                // Cộng overflow cho level tiếp theo (nếu còn)
                currentEXP += overflow;
                if (currentEXP < 0) currentEXP = 0;
                if (currentEXP > expRequired) currentEXP = expRequired;

                UpdateUI();
            }
            else
            {
                UpdateUI();
            }

            yield return new WaitForSeconds(PERCENT_STEP_TIME); // 1% / 0.02s
        }

        expRoutineRunning = false;
    }

    // ===========================================================
    // LEVEL UP ANIMATION – level TMP scale 1 → 2 → 1 (1s)
    // ===========================================================
    private IEnumerator LevelUpAnimation()
    {
        levelUpAnimating = true;

        Transform sliderObj = expSlider.transform;

        // Slider scale (giữ y như bạn muốn)
        Vector3 sliderBase = sliderObj.localScale;
        Vector3 sliderTarget = sliderBase * 1.2f;

        // Level TMP scale 1 → 2 → 1
        Transform levelObj = activeTMP.transform;
        Vector3 levelBase = Vector3.one;
        Vector3 levelMax = new Vector3(2f, 2f, 2f);

        float half = 0.5f;
        float t = 0f;

        // SCALE UP (0 → 0.5s)
        while (t < half)
        {
            t += Time.deltaTime;
            float p = t / half;

            sliderObj.localScale = Vector3.Lerp(sliderBase, sliderTarget, p);
            levelObj.localScale = Vector3.Lerp(levelBase, levelMax, p);

            yield return null;
        }

        // SCALE DOWN (0.5 → 1s)
        t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            float p = t / half;

            sliderObj.localScale = Vector3.Lerp(sliderTarget, sliderBase, p);
            levelObj.localScale = Vector3.Lerp(levelMax, levelBase, p);

            yield return null;
        }

        // RESET SCALE
        sliderObj.localScale = sliderBase;
        levelObj.localScale = levelBase;

        // Lúc này level đã tăng rồi -> swap TMP + cập nhật label level mới
        SwapTMPImmediately();

        levelUpAnimating = false;
    }

    // ===========================================================
    // LEVEL UP LOGIC
    // ===========================================================
    private void LevelUp()
    {
        currentLevel++;

        // Lấy EXP requirement từ expTable:
        // element 0: Lv1 -> Lv2, element 1: Lv2 -> Lv3, ...
        int tableIndex = currentLevel - 1; // Lv2 dùng expTable[1]? -> sai logic cũ
        // SỬA: Lv1 -> Lv2 dùng expTable[0], Lv2 -> Lv3 dùng expTable[1]
        // => tableIndex = currentLevel - 2
        tableIndex = currentLevel - 2;

        if (expTable != null && tableIndex >= 0 && tableIndex < expTable.Length)
        {
            expRequired = expTable[tableIndex];
        }

        // Nếu vượt maxLevel
        if (currentLevel >= maxLevel)
        {
            currentLevel = maxLevel;
            // Khi maxLevel, có thể giữ expRequired như hiện tại,
            // và slider sẽ luôn full do UpdateUI()
        }

        ApplyStatsToPlayer();
    }

    // ===========================================================
    // TMP SWAP ngay lập tức (không delay)
    // ===========================================================
    private void SwapTMPImmediately()
    {
        TMP_Text old = activeTMP;
        activeTMP = inactiveTMP;
        inactiveTMP = old;

        inactiveTMP.gameObject.SetActive(false);
        activeTMP.gameObject.SetActive(true);

        // LÚC NÀY currentLevel ĐÃ TĂNG → hiển thị level mới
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

    // ===========================================================
    // APPLY STATS
    // ===========================================================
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

    private float SumArray(float[] arr, int index)
    {
        float sum = 0f;
        for (int i = 0; i <= index && i < arr.Length; i++)
            sum += arr[i];
        return sum;
    }

    // ===========================================================
    // UPDATE UI – slider + text
    // ===========================================================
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
            {
                expText.text = "Max";
            }
            else
            {
                // text căn theo EXP hiện tại (đã tăng theo stepExp)
                expText.text = $"{currentEXP} / {expRequired} EXP";
            }
        }
    }
}
