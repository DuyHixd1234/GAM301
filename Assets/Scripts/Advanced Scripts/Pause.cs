using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    [Header("UI (assign in Inspector)")]
    public GameObject pausePanel;               // hidden panel that contains Resume/Quit buttons
    public Button resumeButton;
    public Button quitButton;
    public TextMeshProUGUI cooldownText;        // shows "Ready 5-4-3-2-1" and fractional <1

    [Header("Cooldown")]
    [Tooltip("Seconds for the Ready 5..1 then fractional countdown under 1s")]
    public float cooldownSeconds = 5f;

    bool _isPaused;
    bool _isCooldown;
    Coroutine _cooldownCoroutine;

    void Awake()
    {
        // ensure sane defaults
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (cooldownText != null)
            cooldownText.text = string.Empty;
    }

    void OnEnable()
    {
        if (resumeButton != null)
            resumeButton.onClick.AddListener(OnResumePressed);
        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitPressed);
    }

    void OnDisable()
    {
        if (resumeButton != null)
            resumeButton.onClick.RemoveListener(OnResumePressed);
        if (quitButton != null)
            quitButton.onClick.RemoveListener(OnQuitPressed);

        if (_cooldownCoroutine != null)
        {
            StopCoroutine(_cooldownCoroutine);
            _cooldownCoroutine = null;
        }
    }

    void Update()
    {
        // Toggle pause only when not in cooldown
        if (Input.GetKeyDown(KeyCode.Escape) && !_isCooldown)
        {
            if (!_isPaused)
                PauseGame();
            else
                // if currently paused, escape acts like Resume pressed (starts cooldown)
                OnResumePressed();
        }
    }

    void PauseGame()
    {
        _isPaused = true;
        Time.timeScale = 0f; // pause
        if (pausePanel != null)
            pausePanel.SetActive(true);

        // ensure cursor visible so buttons are clickable
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // clear cooldown text while paused
        if (cooldownText != null)
            cooldownText.text = string.Empty;
    }

    public void OnResumePressed()
    {
        if (!_isPaused || _isCooldown) return;

        // hide panel immediately and begin cooldown (game remains paused until cooldown finishes)
        if (pausePanel != null)
            pausePanel.SetActive(false);

        // start cooldown
        if (_cooldownCoroutine != null)
            StopCoroutine(_cooldownCoroutine);
        _cooldownCoroutine = StartCoroutine(ResumeWithCooldownCoroutine(cooldownSeconds));
    }

    IEnumerator ResumeWithCooldownCoroutine(float seconds)
    {
        _isCooldown = true;

        float remaining = seconds;

        // Show initial integer countdown "Ready 5", "Ready 4", ... while remaining >= 1
        while (remaining > 1f)
        {
            int whole = Mathf.CeilToInt(remaining); // e.g. 4.9 -> 5
            if (cooldownText != null)
                cooldownText.text = $"Ready {whole}";
            yield return null; // use unscaled time below
            remaining -= Time.unscaledDeltaTime;
        }

        // For the final second show fractional countdown with one decimal: 0.9,0.8...
        while (remaining > 0f)
        {
            if (cooldownText != null)
                cooldownText.text = $"Ready {remaining:F1}";
            yield return null; // unscaled time
            remaining -= Time.unscaledDeltaTime;
        }

        // ensure 0 shown briefly (optional), then clear and resume
        if (cooldownText != null)
            cooldownText.text = "Ready 0.0";

        // small final frame to make it feel responsive
        yield return null;

        // resume game
        Time.timeScale = 1f;
        _isPaused = false;
        _isCooldown = false;

        if (cooldownText != null)
            cooldownText.text = string.Empty;

        // restore cursor state (hide and lock if desired — adjust to your game's input model)
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        _cooldownCoroutine = null;
    }

    void OnQuitPressed()
    {
        // load Login scene (unscaled time since Time.timeScale may be 0)
        Time.timeScale = 1f;
        _isPaused = false;
        _isCooldown = false;

        // optional: clear UI
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (cooldownText != null)
            cooldownText.text = string.Empty;

        SceneManager.LoadScene("Login");
    }
}