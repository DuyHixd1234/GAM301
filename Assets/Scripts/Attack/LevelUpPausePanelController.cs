using UnityEngine;

public class LevelUpPausePanelController : MonoBehaviour
{
    [Header("References")]
    public EXPLevelSystem expSystem;     // KÉO script EXPLevelSystem vào đây
    public GameObject levelUpPanel;      // Panel nâng cấp (đang ẩn)

    [Header("Settings")]
    public bool autoResumeWhenPanelHidden = true;

    private int lastLevel;
    private bool panelOpenedBySystem = false;

    void Start()
    {
        if (expSystem == null)
        {
            Debug.LogError("Chưa gán EXPLevelSystem!");
            enabled = false;
            return;
        }

        lastLevel = expSystem.currentLevel;

        if (levelUpPanel != null)
            levelUpPanel.SetActive(false);
    }

    void Update()
    {
        if (expSystem == null) return;

        // PHÁT HIỆN LÊN CẤP
        if (expSystem.currentLevel > lastLevel)
        {
            lastLevel = expSystem.currentLevel;
            OpenLevelUpPanel();
        }

        // Nếu panel bị tắt thủ công → resume EXP
        if (panelOpenedBySystem && autoResumeWhenPanelHidden && levelUpPanel != null && !levelUpPanel.activeSelf)
        {
            ResumeExp();
        }
    }

    private void OpenLevelUpPanel()
    {
        if (panelOpenedBySystem) return;

        Debug.Log("LEVEL UP → FREEZE EXP + OPEN PANEL");

        panelOpenedBySystem = true;

        // ❄️ ĐÓNG BĂNG EXP (slider dừng)
        expSystem.enabled = false;

        if (levelUpPanel != null)
            levelUpPanel.SetActive(true);
    }

    public void ClosePanelAndResume()
    {
        if (!panelOpenedBySystem) return;

        if (levelUpPanel != null)
            levelUpPanel.SetActive(false);

        ResumeExp();
    }

    private void ResumeExp()
    {
        Debug.Log("RESUME EXP PROGRESS");

        expSystem.enabled = true;   // ▶️ Cho EXP chạy lại
        panelOpenedBySystem = false;

        // Cập nhật lại level để tránh trigger lặp
        lastLevel = expSystem.currentLevel;
    }
}
