using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BossUI : MonoBehaviour
{
    [Header("References")]
    public EnemyStats bossStats;
    public Slider hpSlider;
    public TMP_Text hpPercentText;

    [Header("Victory Panel")]
    public GameObject victoryPanel;   // ★ Gán panel chiến thắng

    [Header("Intro")]
    public float introDuration = 1f;

    private bool introFinished = false;
    private bool bossDefeated = false;

    void Start()
    {
        if (bossStats == null)
        {
            Debug.LogError("BossUI: Chưa gán EnemyStats!");
            return;
        }

        if (victoryPanel) victoryPanel.SetActive(false);

        if (hpSlider)
        {
            hpSlider.maxValue = bossStats.maxHP;
            hpSlider.value = 0;
        }

        UpdateText(0);

        StartCoroutine(IntroFill());
    }

    IEnumerator IntroFill()
    {
        float time = 0f;

        while (time < introDuration)
        {
            time += Time.deltaTime;

            float t = time / introDuration;
            float value = Mathf.Lerp(0, bossStats.maxHP, t);

            if (hpSlider)
            {
                hpSlider.value = value;
            }

            UpdateText((value / bossStats.maxHP) * 100f);

            yield return null;
        }

        if (hpSlider)
        {
            hpSlider.value = bossStats.maxHP;
        }

        UpdateText(100);

        introFinished = true;
    }

    void Update()
    {
        if (bossDefeated) return;

        // 1) Nếu bossStats đã bị Destroy → coi như boss chết
        if (bossStats == null)
        {
            TriggerBossDefeated();
            return;
        }

        float hp = Mathf.Clamp(bossStats.GetCurrentHP(), 0, bossStats.maxHP);

        // 2) Boss HP <= 0 → thắng
        if (hp <= 0f)
        {
            TriggerBossDefeated();
            return;
        }

        // 3) Boss còn sống, intro xong thì cập nhật thanh máu
        if (!introFinished) return;

        float percent = (hp / bossStats.maxHP) * 100f;

        if (hpSlider)
            hpSlider.value = hp;

        UpdateText(percent);
        UpdateColor(percent);
    }

    // =========================================================
    //   BOSS DEFEATED HANDLER
    // =========================================================
    private void TriggerBossDefeated()
    {
        if (bossDefeated) return;
        bossDefeated = true;

        // Tắt slider + text HP
        if (hpSlider)
            hpSlider.gameObject.SetActive(false);

        if (hpPercentText)
            hpPercentText.gameObject.SetActive(false);

        // Bật panel thắng
        if (victoryPanel)
            victoryPanel.SetActive(true);
    }

    // =========================================================
    //   UPDATE TEXT DISPLAY
    // =========================================================
    void UpdateText(float percent)
    {
        if (hpPercentText == null) return;

        if (percent >= 10f)
        {
            hpPercentText.text = Mathf.FloorToInt(percent) + "%";
        }
        else
        {
            float p = Mathf.Clamp(percent, 0.1f, 9.9f);
            hpPercentText.text = p.ToString("0.0") + "%";
        }
    }

    // =========================================================
    //   COLOR GRADIENT SYSTEM
    // =========================================================
    void UpdateColor(float percent)
    {
        if (hpPercentText == null) return;

        // MAU THEO CAC GIAI ĐOẠN: Xanh → Xanh dương → Tím → Vàng → Cam → Đỏ
        Color cGreen = new Color(0.0f, 1.0f, 0.0f);      // 100%
        Color cBlue = new Color(0.0f, 0.6f, 1.0f);      // 80%
        Color cPurple = new Color(0.6f, 0.2f, 1.0f);      // 60%
        Color cYellow = new Color(1.0f, 0.9f, 0.0f);      // 40%
        Color cOrange = new Color(1.0f, 0.5f, 0.0f);      // 20%
        Color cRed = new Color(1.0f, 0.1f, 0.1f);      // 0%

        Color final;

        if (percent >= 80)
            final = Color.Lerp(cBlue, cGreen, (percent - 80f) / 20f);
        else if (percent >= 60)
            final = Color.Lerp(cPurple, cBlue, (percent - 60f) / 20f);
        else if (percent >= 40)
            final = Color.Lerp(cYellow, cPurple, (percent - 40f) / 20f);
        else if (percent >= 20)
            final = Color.Lerp(cOrange, cYellow, (percent - 20f) / 20f);
        else
            final = Color.Lerp(cRed, cOrange, percent / 20f);

        hpPercentText.color = final;
    }
}
