using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

[DisallowMultipleComponent]
public class PopupTextEffect : MonoBehaviour
{
    [Header("Bounce Settings")]
    public float bounceHeight = 40f;        // độ nảy lên
    public float bounceDuration = 0.3f;     // thời gian nảy

    [Header("Slide + Fade Out Settings")]
    public float slideDistance = 80f;       // trượt xuống bao xa
    public float slideDuration = 1f;        // thời gian trượt
    public float fadeDuration = 1f;         // thời gian mờ

    [Header("Reset Options")]
    public bool resetOnDisable = true;

    // Internal
    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private Vector2 initialPos;
    private Vector3 initialScale;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        initialPos = rect.anchoredPosition;
        initialScale = transform.localScale;
    }

    private void OnEnable()
    {
        StopAllCoroutines();

        // reset về trạng thái gốc
        rect.anchoredPosition = initialPos;
        transform.localScale = initialScale;
        canvasGroup.alpha = 1f;

        StartCoroutine(DoEffect());
    }

    private void OnDisable()
    {
        if (!resetOnDisable) return;

        StopAllCoroutines();
        rect.anchoredPosition = initialPos;
        transform.localScale = initialScale;
        canvasGroup.alpha = 1f;
    }

    IEnumerator DoEffect()
    {
        // -------------------------------
        // 1) BOUNCE UP (POP EFFECT)
        // -------------------------------
        Vector2 startPos = initialPos;
        Vector2 endPos = initialPos + new Vector2(0, bounceHeight);

        float timer = 0f;
        while (timer < bounceDuration)
        {
            float t = timer / bounceDuration;
            t = Mathf.Sin(t * Mathf.PI * 0.5f);     // Ease-Out
            rect.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            timer += Time.deltaTime;
            yield return null;
        }
        rect.anchoredPosition = endPos;

        // -------------------------------
        // 2) SLIDE DOWN + FADE OUT (PARALLEL)
        // -------------------------------
        Vector2 slideStart = rect.anchoredPosition;
        Vector2 slideTarget = slideStart - new Vector2(0, slideDistance);

        timer = 0f;
        while (timer < slideDuration)
        {
            float t = timer / slideDuration;

            // slide
            rect.anchoredPosition = Vector2.Lerp(slideStart, slideTarget, t);

            // fade
            float ft = timer / fadeDuration;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, ft);

            timer += Time.deltaTime;
            yield return null;
        }

        rect.anchoredPosition = slideTarget;
        canvasGroup.alpha = 0f;

        // -------------------------------
        // 3) OFF OBJECT SAU KHI HIỆU ỨNG XONG
        // -------------------------------
        gameObject.SetActive(false);
    }
}
