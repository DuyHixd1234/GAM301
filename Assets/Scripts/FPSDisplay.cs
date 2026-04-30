using UnityEngine;
using TMPro;

public class FPSDisplay : MonoBehaviour
{
    [Header("Reference")]
    public TextMeshProUGUI fpsText;

    [Header("Update Settings")]
    public float updateInterval = 0.5f;

    private float timer;
    private int frameCount;

    void Update()
    {
        timer += Time.unscaledDeltaTime;
        frameCount++;

        if (timer >= updateInterval)
        {
            int fps = Mathf.RoundToInt(frameCount / timer);
            UpdateFPSUI(fps);

            timer = 0f;
            frameCount = 0;
        }
    }

    void UpdateFPSUI(int fps)
    {
        fpsText.text = "FPS: " + fps;

        if (fps >= 30)
        {
            fpsText.color = Color.green;
        }
        else if (fps >= 16)
        {
            fpsText.color = Color.yellow;
        }
        else
        {
            fpsText.color = Color.red;
        }
    }
}
