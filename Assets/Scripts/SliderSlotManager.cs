using UnityEngine;
using UnityEngine.UI;

public class SliderSlotManager : MonoBehaviour
{
    [Header("Sample Slots (Gi? ch? 1 -> 6)")]
    public GameObject[] sampleSlots = new GameObject[6];

    [Header("Official Sliders")]
    public GameObject[] officialSliders = new GameObject[6];

    private GameObject[] currentInSlot = new GameObject[6];

    void Update()
    {
        CheckSliders();
    }

    void CheckSliders()
    {
        for (int i = 0; i < officialSliders.Length; i++)
        {
            GameObject slider = officialSliders[i];

            if (slider == null) continue;

            // N?u slider ?ang active và ch?a n?m trong slot
            if (slider.activeSelf && !IsAlreadyInSlot(slider))
            {
                AssignToNextSlot(slider);
            }
        }
    }

    bool IsAlreadyInSlot(GameObject slider)
    {
        for (int i = 0; i < currentInSlot.Length; i++)
        {
            if (currentInSlot[i] == slider)
                return true;
        }
        return false;
    }

    void AssignToNextSlot(GameObject slider)
    {
        for (int i = 0; i < currentInSlot.Length; i++)
        {
            if (currentInSlot[i] == null)
            {
                RectTransform slotRect = sampleSlots[i].GetComponent<RectTransform>();
                RectTransform sliderRect = slider.GetComponent<RectTransform>();

                // Di chuy?n slider vào v? trí slot
                sliderRect.SetParent(slotRect.parent);
                sliderRect.position = slotRect.position;

                currentInSlot[i] = slider;

                // T?t sample slot
                sampleSlots[i].SetActive(false);

                return;
            }
        }
    }
}
