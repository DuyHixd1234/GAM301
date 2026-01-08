using UnityEngine;
using TMPro;

public class PlayerFailSystem : MonoBehaviour
{
    [Header("References")]
    public PlayerStats player;
    public WaveTimer waveTimer;

    [Header("UI")]
    public TMP_Text newbieProtectText;   // "Bảo vệ tân thủ: XXs"
    public GameObject failPanel;         // Panel thua game

    private bool gameEnded = false;

    void Start()
    {
        if (failPanel != null) failPanel.SetActive(false);

        if (newbieProtectText != null)
            newbieProtectText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (gameEnded) return;
        if (!player || !waveTimer) return;

        HandleNewbieProtectUI();
        CheckPlayerDeath();
    }

    // ======================================================
    // HIỂN THỊ “Bảo vệ tân thủ”
    // ======================================================
    void HandleNewbieProtectUI()
    {
        if (newbieProtectText == null) return;

        // Phase 1 → hiển thị
        if (waveTimer.currentPhase == 1)
        {
            newbieProtectText.gameObject.SetActive(true);

            // Phase 1 kéo dài đến phase2Start → tính thời gian còn lại
            float timeLeft = waveTimer.timerSlider.value;
            float remainingPhase1 = Mathf.Clamp(timeLeft - waveTimer.phase2Start, 0, 999);

            newbieProtectText.text = $"Bảo vệ tân thủ: {Mathf.CeilToInt(remainingPhase1)}s";
        }
        else
        {
            // Qua phase 2 hoặc 3 → tắt
            newbieProtectText.gameObject.SetActive(false);
        }
    }

    // ======================================================
    // KIỂM TRA NGƯỜI CHƠI CHẾT
    // ======================================================
    void CheckPlayerDeath()
    {
        // Player chưa chết
        if (player.currentHP > 0) return;

        // Player chết trong phase 1 → KHÔNG thua
        if (waveTimer.currentPhase == 1)
        {
            return;
        }

        // Player chết trong phase 2, 3 hoặc timer đã hết → THUA GAME
        TriggerFailState();
    }

    // ======================================================
    // XỬ LÝ FAIL
    // ======================================================
    void TriggerFailState()
    {
        if (gameEnded) return;
        gameEnded = true;

        // Pause game
        Time.timeScale = 0f;

        // Bật panel thua
        if (failPanel != null)
            failPanel.SetActive(true);

        // Tắt UI bảo vệ tân thủ
        if (newbieProtectText != null)
            newbieProtectText.gameObject.SetActive(false);
    }
}
