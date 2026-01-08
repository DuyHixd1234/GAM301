using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CountDown : MonoBehaviour
{
    [Header("UI References (assign in Inspector)")]
    public TextMeshProUGUI countdownText;
    public Button startButton;

    [Header("Timing")]
    [Tooltip("Seconds per step (3, 2, 1, START)")]
    public float stepDuration = 1f;

    // Sequence shown on each click
    private readonly string[] _sequence = {"1", "START" };

    private Coroutine _runningCoroutine;

    void OnEnable()
    {
        if (startButton != null)
            startButton.onClick.AddListener(OnStartButtonClicked);
    }

    void OnDisable()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(OnStartButtonClicked);

        if (_runningCoroutine != null)
        {
            StopCoroutine(_runningCoroutine);
            _runningCoroutine = null;
        }
    }

    /// <summary>
    /// Called by the assigned Button (or can be invoked externally).
    /// Restarts the countdown coroutine when clicked.
    /// </summary>
    public void OnStartButtonClicked()
    {
        if (_runningCoroutine != null)
        {
            StopCoroutine(_runningCoroutine);
            _runningCoroutine = null;
        }

        _runningCoroutine = StartCoroutine(CountdownRoutine());
    }

    private IEnumerator CountdownRoutine()
    {
        if (countdownText == null)
            yield break;

        for (int i = 0; i < _sequence.Length; i++)
        {
            countdownText.text = _sequence[i];
            yield return new WaitForSeconds(stepDuration);
        }

        // Optionally keep "START" briefly, then clear
        yield return new WaitForSeconds(0.5f);
        countdownText.text = string.Empty;

        _runningCoroutine = null;
    }
}
