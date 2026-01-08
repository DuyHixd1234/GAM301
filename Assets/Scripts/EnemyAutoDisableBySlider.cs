using UnityEngine;
using UnityEngine.UI;

public class EnemyAutoDisableBySlider : MonoBehaviour
{
    [Header("Slider Wave Timer")]
    public GameObject sliderTimer;   // Gán slider vào đây

    void Update()
    {
        if (sliderTimer == null) return;

        // Khi slider bị tắt -> enemy tự tắt
        if (!sliderTimer.activeInHierarchy)
            gameObject.SetActive(false);
    }
}
