using UnityEngine;

public class DirectionalLightFadeByPhase : MonoBehaviour
{
    [Header("References")]
    public WaveTimer timer;                // GÁN WaveTimer vào đây
    public Light directionalLight;         // GÁN Directional Light

    private Color fullColor = Color.white; // 100% brightness (RGB 255)
    private Color zeroColor = Color.black; // 0% brightness (RGB 0)

    void Start()
    {
        if (directionalLight == null)
            directionalLight = GetComponent<Light>();

        if (timer == null)
            Debug.LogError("DirectionalLightFadeByPhase: CHƯA GÁN WaveTimer!");
    }

    void Update()
    {
        if (timer == null || directionalLight == null) return;

        float timeLeft = timer.timerSlider.value;

        // ---- PHASE 1: giữ nguyên 100% ----
        if (timer.currentPhase == 1)
        {
            directionalLight.color = fullColor;
            return;
        }

        // ---- PHASE 2: giữ nguyên 100% (hoặc 70% nếu bạn muốn) ----
        if (timer.currentPhase == 2)
        {
            directionalLight.color = fullColor;
            return;
        }

        // ---- PHASE 3: FADING ----
        // Phase 3 kéo dài từ: timeLeft == phase3Start -> 0s
        float phase3Length = timer.phase3Start;  // ví dụ 60s
        float t = Mathf.InverseLerp(phase3Length, 0f, timeLeft);

        // Tính ra màu fade từ trắng → đen
        Color c = Color.Lerp(fullColor, zeroColor, t);

        directionalLight.color = c;
    }
}
