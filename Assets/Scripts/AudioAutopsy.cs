using UnityEngine;

public class AudioAutopsy : MonoBehaviour
{
    public AudioClip testClip;

    void Awake()
    {
        Debug.Log("=== AUDIO AUTOPSY START ===");

        // 1. Audio Listener (API mới)
        var listeners = Object.FindObjectsByType<AudioListener>(
            FindObjectsSortMode.None
        );

        Debug.Log("AudioListener count = " + listeners.Length);

        foreach (var l in listeners)
        {
            Debug.Log($"Listener: {l.name} | enabled={l.enabled}");
        }

        Debug.Log("AudioListener.pause = " + AudioListener.pause);
        Debug.Log("AudioListener.volume = " + AudioListener.volume);

        // 2. Time scale
        Debug.Log("Time.timeScale = " + Time.timeScale);

        // 3. Audio system
        Debug.Log("Output Sample Rate = " + AudioSettings.outputSampleRate);
        Debug.Log("Speaker Mode = " + AudioSettings.speakerMode);

        // 4. Test play
        if (testClip == null)
        {
            Debug.LogError("❌ testClip = NULL (chưa gán AudioClip)");
        }
        else
        {
            Debug.Log("✅ testClip length = " + testClip.length);
            AudioSource.PlayClipAtPoint(testClip, Vector3.zero);
            Debug.Log("▶️ PlayClipAtPoint CALLED");
        }

        Debug.Log("=== AUDIO AUTOPSY END ===");
    }
}
