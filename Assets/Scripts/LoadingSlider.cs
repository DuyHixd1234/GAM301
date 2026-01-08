using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LoadingSlider : MonoBehaviour
{
    public Slider slider;
    public TMP_Text percentText;
    public TMP_Text loadingText;

    public float duration = 3f;
    public string targetScene = "Game";

    private Coroutine loadCoroutine;
    private Coroutine blinkCoroutine;

    void OnEnable()
    {
        Debug.Log("[LoadingSlider] OnEnable → Auto RestartLoading()");
        RestartLoading();
    }

    public void RestartLoading()
    {
        Debug.Log("[LoadingSlider] RestartLoading() CALLED");

        StopAllCoroutines();

        loadCoroutine = null;
        blinkCoroutine = null;

        slider.value = 0f;
        percentText.text = "0%";
        loadingText.alpha = 1f;

        loadCoroutine = StartCoroutine(Process());
        blinkCoroutine = StartCoroutine(Blink());
    }

    IEnumerator Process()
    {
        Debug.Log("[LoadingSlider] PROCESS coroutine STARTED");

        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);

            slider.value = p;
            percentText.text = Mathf.RoundToInt(p * 100) + "%";

            yield return null;
        }

        slider.value = 1f;
        percentText.text = "100%";

        SceneManager.LoadScene(targetScene, LoadSceneMode.Single);
    }

    IEnumerator Blink()
    {
        Debug.Log("[LoadingSlider] BLINK coroutine STARTED");

        while (true)
        {
            loadingText.alpha = 1f;
            yield return new WaitForSeconds(0.3f);

            loadingText.alpha = 0.2f;
            yield return new WaitForSeconds(0.3f);
        }
    }
}
