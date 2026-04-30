using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
[System.Serializable]
public class WeaponSlot
{
    public Button aButton;
    public Button[] bButtons;
}

public class WeaponUpgradePanelController : MonoBehaviour
{
    public WeaponSlot[] slots;
    public RectTransform[] sampleButtons = new RectTransform[3];
    public Button refreshButton;
    public Transform displayParent;
    public float showDelay = 0.2f;

    [Header("Time slowdown")]
    [Tooltip("Minimum timescale to use after the panel has been open for DelayBeforeSlow seconds (must be > 0).")]
    [Range(0.01f, 1f)]
    public float minTimeScale = 0.1f;
    [Tooltip("Delay in realtime seconds before slowing the game (unaffected by Time.timeScale).")]
    public float DelayBeforeSlow = 2f;

    [Header("Auto-select UI")]
    public Toggle autoSelectToggle;                 // toggle to enable/disable auto selection
    public TextMeshProUGUI autoSelectToggleLabel;   // TMP label text that shows "Tự động chọn ngẫu nhiên: Bật/ Tắt"
    public TextMeshProUGUI autoSelectCountdownText; // TMP countdown display: "Tự động chọn ngẫu nhiên sau: 5 4 3 ..."
    [Range(1, 30)]
    public int autoSelectCountdownSeconds = 5;      // countdown length in realtime seconds

    private Coroutine showCoroutine;

    // time-slow coroutine handle + originals
    private Coroutine timeSlowCoroutine;
    private float originalTimeScale = 1f;
    private float originalFixedDeltaTime = 0.02f;

    // auto select coroutine handle
    private Coroutine autoSelectCoroutine;

    private class DisplayedInfo
    {
        public Button button;
        public Transform originalParent;
        public int originalSiblingIndex;
        public bool originalActive;
        public UnityAction manualClickListener;
    }
    private List<DisplayedInfo> currentDisplayed = new List<DisplayedInfo>();

    void Awake()
    {
        if (!displayParent) displayParent = transform;

        if (refreshButton)
        {
            refreshButton.onClick.RemoveListener(OnRefreshClicked);
            refreshButton.onClick.AddListener(OnRefreshClicked);
        }

        if (autoSelectToggle)
        {
            autoSelectToggle.onValueChanged.RemoveListener(OnAutoSelectToggleChanged);
            autoSelectToggle.onValueChanged.AddListener(OnAutoSelectToggleChanged);
        }
    }

    void OnEnable()
    {
        // Ensure refresh button is active and interactable whenever the panel is enabled.
        if (refreshButton)
        {
            if (refreshButton.gameObject != null)
                refreshButton.gameObject.SetActive(true);
            refreshButton.interactable = true;
        }

        // Update toggle label initial state
        UpdateAutoSelectToggleLabel();

        // clear countdown text
        if (autoSelectCountdownText != null) autoSelectCountdownText.text = "";

        RestoreAllDisplayedSafe();

        if (showCoroutine != null) StopCoroutine(showCoroutine);
        showCoroutine = StartCoroutine(ShowRandomOptionsRoutine());

        // store originals for restoring later
        originalTimeScale = Time.timeScale;
        originalFixedDeltaTime = Time.fixedDeltaTime;

        // ensure any previous slow coroutine is stopped and start new delay
        if (timeSlowCoroutine != null) StopCoroutine(timeSlowCoroutine);
        timeSlowCoroutine = StartCoroutine(SlowTimeAfterDelayRealtime());
    }

    void OnDisable()
    {
        if (showCoroutine != null) StopCoroutine(showCoroutine);
        showCoroutine = null;

        if (timeSlowCoroutine != null) StopCoroutine(timeSlowCoroutine);
        timeSlowCoroutine = null;

        if (autoSelectCoroutine != null) StopCoroutine(autoSelectCoroutine);
        autoSelectCoroutine = null;

        // Restore time to normal when panel closes
        Time.timeScale = 1f;
        Time.fixedDeltaTime = originalFixedDeltaTime;

        // clear countdown text
        if (autoSelectCountdownText != null) autoSelectCountdownText.text = "";
    }

    public void ForceRestoreBeforeClose()
    {
        RestoreAllDisplayedSafe();
    }

    // Refresh button now always available. Clicking it:
    // - immediately restores time scale to normal
    // - restarts the slowdown delay (so slowdown will happen again after DelayBeforeSlow)
    // - refreshes the displayed options
    public void OnRefreshClicked()
    {
        // Stop any pending auto-select so we restart after refresh
        if (autoSelectCoroutine != null)
        {
            StopCoroutine(autoSelectCoroutine);
            autoSelectCoroutine = null;
        }
        if (autoSelectCountdownText != null) autoSelectCountdownText.text = "";

        // Restore time immediately
        if (timeSlowCoroutine != null)
        {
            StopCoroutine(timeSlowCoroutine);
            timeSlowCoroutine = null;
        }
        Time.timeScale = 1f;
        Time.fixedDeltaTime = originalFixedDeltaTime;

        // Restart the delayed slowdown so it will count again after DelayBeforeSlow
        timeSlowCoroutine = StartCoroutine(SlowTimeAfterDelayRealtime());

        // Refresh visuals/options
        if (showCoroutine != null) StopCoroutine(showCoroutine);
        showCoroutine = StartCoroutine(RefreshRoutine());

        // Keep refresh button available ("fresh")
        if (refreshButton) refreshButton.interactable = true;
    }

    IEnumerator RefreshRoutine()
    {
        RestoreAllDisplayedSafe();
        yield return new WaitForSeconds(0.05f);
        yield return StartCoroutine(ShowRandomOptionsRoutine());
    }

    IEnumerator ShowRandomOptionsRoutine()
    {
        // Clear any previous auto-select
        if (autoSelectCoroutine != null)
        {
            StopCoroutine(autoSelectCoroutine);
            autoSelectCoroutine = null;
            if (autoSelectCountdownText != null) autoSelectCountdownText.text = "";
        }

        List<Button> candidates = CollectCandidatesSafe();
        if (candidates.Count == 0) yield break;

        List<Button> chosen = PickRandomUnique(candidates, sampleButtons.Length);

        for (int i = 0; i < sampleButtons.Length; i++)
        {
            if (i >= chosen.Count) break;

            Button orig = chosen[i];
            if (!orig) continue; // UNITY NULL SAFE

            RectTransform sample = sampleButtons[i];
            if (!sample) continue;

            // Save original state if the object still exists
            DisplayedInfo info = new DisplayedInfo();
            info.button = orig;
            info.originalParent = orig.transform ? orig.transform.parent : null;
            info.originalSiblingIndex = orig.transform ? orig.transform.GetSiblingIndex() : 0;
            info.originalActive = orig.gameObject ? orig.gameObject.activeSelf : false;

            // Add manual click listener to cancel auto-select when user clicks manually
            info.manualClickListener = () => OnManualSelect(info);
            orig.onClick.AddListener(info.manualClickListener);

            currentDisplayed.Add(info);

            // Activate if exists
            if (orig.gameObject) orig.gameObject.SetActive(true);

            // Move transform if present
            if (orig.transform)
            {
                orig.transform.SetParent(sample.parent, true);
                orig.transform.position = sample.position;
                orig.transform.localScale = Vector3.one;
            }

            if (orig) orig.interactable = true;

            yield return new WaitForSeconds(showDelay);
        }

        showCoroutine = null;

        // If auto-select toggle is enabled, start countdown coroutine (realtime)
        if (autoSelectToggle != null && autoSelectToggle.isOn)
        {
            if (autoSelectCoroutine != null) StopCoroutine(autoSelectCoroutine);
            autoSelectCoroutine = StartCoroutine(AutoSelectRoutine());
        }
    }

    // Called when user manually clicks a displayed button
    private void OnManualSelect(DisplayedInfo info)
    {
        // Cancel auto select if running
        if (autoSelectCoroutine != null)
        {
            StopCoroutine(autoSelectCoroutine);
            autoSelectCoroutine = null;
            if (autoSelectCountdownText != null) autoSelectCountdownText.text = "";
        }

        // Remove manual listeners on others to avoid lingering delegates.
        for (int i = currentDisplayed.Count - 1; i >= 0; i--)
        {
            var d = currentDisplayed[i];
            if (d == null || d.button == null) continue;
            if (d != info && d.manualClickListener != null)
            {
                d.button.onClick.RemoveListener(d.manualClickListener);
                d.manualClickListener = null;
            }
        }
    }

    private IEnumerator AutoSelectRoutine()
    {
        if (currentDisplayed.Count == 0) yield break;

        int remaining = Mathf.Max(1, autoSelectCountdownSeconds);
        while (remaining > 0)
        {
            if (autoSelectCountdownText != null)
                autoSelectCountdownText.text = $"Tự chọn sau {remaining}s";
            yield return new WaitForSecondsRealtime(1f);

            // If toggle turned off or panel closed, cancel
            if (autoSelectToggle == null || !autoSelectToggle.isOn) yield break;
            if (!gameObject.activeInHierarchy) yield break;

            remaining--;
        }

        // Final clear / ensure list still valid
        if (currentDisplayed.Count == 0) yield break;

        // Build list of still-valid displayed infos
        List<DisplayedInfo> valid = new List<DisplayedInfo>();
        foreach (var d in currentDisplayed)
            if (d != null && d.button != null)
                valid.Add(d);

        if (valid.Count == 0) yield break;

        int idx = Random.Range(0, valid.Count);
        DisplayedInfo chosen = valid[idx];

        // Disable (hide) the other buttons immediately
        foreach (var d in valid)
        {
            if (d == chosen) continue;
            if (d.manualClickListener != null && d.button != null)
            {
                d.button.onClick.RemoveListener(d.manualClickListener);
                d.manualClickListener = null;
            }
            if (d.button != null && d.button.gameObject != null)
                d.button.gameObject.SetActive(false); // "tắt 2 button không được chọn"
        }

        // Wait 1 second so player can see which button was selected
        yield return new WaitForSecondsRealtime(1f);

        // invoke chosen button click (if still present)
        if (chosen.button != null)
            chosen.button.onClick.Invoke();

        // clear countdown text
        if (autoSelectCountdownText != null) autoSelectCountdownText.text = "";

        autoSelectCoroutine = null;
    }

    private void OnAutoSelectToggleChanged(bool isOn)
    {
        UpdateAutoSelectToggleLabel();

        // If turned off, cancel any active auto-select countdown
        if (!isOn)
        {
            if (autoSelectCoroutine != null)
            {
                StopCoroutine(autoSelectCoroutine);
                autoSelectCoroutine = null;
            }
            if (autoSelectCountdownText != null) autoSelectCountdownText.text = "";
        }
        else
        {
            // If turned on and options are already shown, start auto-select
            if (currentDisplayed.Count > 0)
            {
                if (autoSelectCoroutine != null) StopCoroutine(autoSelectCoroutine);
                autoSelectCoroutine = StartCoroutine(AutoSelectRoutine());
            }
        }
    }

    private void UpdateAutoSelectToggleLabel()
    {
        if (autoSelectToggleLabel == null || autoSelectToggle == null) return;
        autoSelectToggleLabel.text = "Tự động chọn " + (autoSelectToggle.isOn ? "" : "");
    }

    private List<Button> CollectCandidatesSafe()
    {
        List<Button> list = new List<Button>();
        if (slots == null) return list;

        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];
            if (slot == null) continue;

            if (i == 0)
            {
                if (slot.bButtons != null)
                    foreach (var b in slot.bButtons)
                        if (b) list.Add(b);
                continue;
            }

            if (slot.aButton)
                list.Add(slot.aButton);
            else if (slot.bButtons != null)
                foreach (var b in slot.bButtons)
                    if (b) list.Add(b);
        }
        return list;
    }

    private List<Button> PickRandomUnique(List<Button> source, int count)
    {
        List<Button> copy = new List<Button>(source);
        List<Button> chosen = new List<Button>();
        int take = Mathf.Min(count, copy.Count);

        for (int i = 0; i < take; i++)
        {
            int idx = Random.Range(0, copy.Count);
            chosen.Add(copy[idx]);
            copy.RemoveAt(idx);
        }
        return chosen;
    }

    private void RestoreAllDisplayedSafe()
    {
        for (int i = currentDisplayed.Count - 1; i >= 0; i--)
        {
            var info = currentDisplayed[i];
            if (info == null)
            {
                currentDisplayed.RemoveAt(i);
                continue;
            }

            Button btn = info.button;

            // Remove the manual click listener if present
            if (info.manualClickListener != null && btn != null)
            {
                btn.onClick.RemoveListener(info.manualClickListener);
                info.manualClickListener = null;
            }

            if (btn != null && btn.transform && info.originalParent)
            {
                btn.transform.SetParent(info.originalParent, false);
                btn.transform.SetSiblingIndex(Mathf.Clamp(info.originalSiblingIndex, 0, info.originalParent.childCount));
            }

            if (btn != null && btn.gameObject)
                btn.gameObject.SetActive(info.originalActive);

            currentDisplayed.RemoveAt(i);
        }
    }

    private IEnumerator SlowTimeAfterDelayRealtime()
    {
        // Wait in realtime so the delay is unaffected by Time.timeScale
        yield return new WaitForSecondsRealtime(DelayBeforeSlow);

        // If the panel was disabled during the wait, don't change time.
        if (!this || !gameObject.activeInHierarchy || !enabled) yield break;

        // Only slow down if minTimeScale is sensible
        float target = Mathf.Clamp(minTimeScale, 0.01f, 1f);

        // Apply slow timescale and adjust fixedDeltaTime to keep physics stable.
        Time.timeScale = target;
        Time.fixedDeltaTime = originalFixedDeltaTime * target;

        timeSlowCoroutine = null;
        yield break;
    }
}