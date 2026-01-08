using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WaveTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float totalTime = 300f;
    public float phase2Start = 150f;
    public float phase3Start = 60f;

    [Header("UI")]
    public Slider timerSlider;
    public TMP_Text timerText;

    [Header("Phase Notices")]
    public TMP_Text phase2Notice;
    public TMP_Text phase3Notice;

    [Header("Countdown Notices")]
    public TMP_Text notice10s;
    public TMP_Text notice5s;
    public TMP_Text finalNotice;

    [Header("Colors")]
    public Color phase1Color = Color.green;
    public Color phase2Color = Color.yellow;
    public Color phase3Color = Color.red;

    public int currentPhase { get; private set; }

    bool show10, show5, showFinal;

    [Header("Extra Activate On End")]
    public GameObject activateOnEnd;        // bật khi hết giờ
    public Slider sliderOnEnd;              // slider đang ẩn → bật khi hết giờ

    void Start()
    {
        currentPhase = 1;

        timerSlider.maxValue = totalTime;
        timerSlider.value = totalTime;

        DisableAllTMP();
        StartCoroutine(TimerRoutine());
    }

    void DisableAllTMP()
    {
        if (phase2Notice != null) phase2Notice.gameObject.SetActive(false);
        if (phase3Notice != null) phase3Notice.gameObject.SetActive(false);

        if (notice10s != null) notice10s.gameObject.SetActive(false);
        if (notice5s != null) notice5s.gameObject.SetActive(false);
        if (finalNotice != null) finalNotice.gameObject.SetActive(false);
    }

    IEnumerator FadeTMP(TMP_Text text)
    {
        if (text == null) yield break;

        text.gameObject.SetActive(true);
        text.alpha = 0f;

        float t = 0f;

        // fade in
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            text.alpha = Mathf.Clamp01(t / 0.5f);
            yield return null;
        }

        // fade out
        t = 0f;
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            text.alpha = 1f - Mathf.Clamp01(t / 0.5f);
            yield return null;
        }

        text.gameObject.SetActive(false);
    }

    IEnumerator TimerRoutine()
    {
        float timeLeft = totalTime;

        while (timeLeft > 0f)
        {
            timeLeft -= Time.deltaTime;
            if (timeLeft < 0f) timeLeft = 0f;

            timerSlider.value = timeLeft;

            UpdatePhase(timeLeft);
            UpdateColor();
            UpdateTimeText(timeLeft);
            CheckCountdown(timeLeft);

            yield return null;
        }

        // =============================
        //       HẾT GIỜ TẠI ĐÂY
        // =============================
        timerSlider.gameObject.SetActive(false);

        // bật gameobject bạn muốn
        if (activateOnEnd != null)
            activateOnEnd.SetActive(true);

        // bật slider đang ẩn
        if (sliderOnEnd != null)
            sliderOnEnd.gameObject.SetActive(true);

        // báo cho spawner
        FindAnyObjectByType<EnemySpawner>()?.OnBattleStart();
    }

    void UpdatePhase(float timeLeft)
    {
        int last = currentPhase;

        if (timeLeft <= phase3Start) currentPhase = 3;
        else if (timeLeft <= phase2Start) currentPhase = 2;
        else currentPhase = 1;

        if (currentPhase != last)
        {
            if (currentPhase == 2 && phase2Notice != null)
                StartCoroutine(FadeTMP(phase2Notice));

            if (currentPhase == 3 && phase3Notice != null)
                StartCoroutine(FadeTMP(phase3Notice));
        }
    }

    void UpdateColor()
    {
        Color c =
            currentPhase == 1 ? phase1Color :
            currentPhase == 2 ? phase2Color :
            phase3Color;

        if (timerSlider.fillRect != null)
        {
            var img = timerSlider.fillRect.GetComponent<Image>();
            if (img != null) img.color = c;
        }

        if (timerText != null)
            timerText.color = c;
    }

    void UpdateTimeText(float timeLeft)
    {
        int m = Mathf.FloorToInt(timeLeft / 60f);
        int s = Mathf.FloorToInt(timeLeft % 60f);
        if (timerText != null)
            timerText.text = $"{m:00}:{s:00}";
    }

    void CheckCountdown(float timeLeft)
    {
        // bạn bảo tăng 1.3s → dùng 11.3 và 6.3 để trigger
        if (!show10 && timeLeft <= 11.3f && timeLeft > 10.3f)
        {
            show10 = true;
            if (notice10s != null) StartCoroutine(FadeTMP(notice10s));
        }

        if (!show5 && timeLeft <= 6.3f && timeLeft > 5.3f)
        {
            show5 = true;
            if (notice5s != null) StartCoroutine(FadeTMP(notice5s));
        }

        if (!showFinal && timeLeft <= 1f)
        {
            showFinal = true;
            if (finalNotice != null) StartCoroutine(FadeTMP(finalNotice));
        }
    }
}
