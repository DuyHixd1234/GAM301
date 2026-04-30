using UnityEngine;

public class GlobalPercentManager : MonoBehaviour
{
    [Header("Global Percent")]
    [Range(0f, 1000f)]
    public float currentPercent = 0f;

    public void AddPercent(float amount)
    {
        currentPercent += amount;
    }

    public float GetPercent()
    {
        return currentPercent;
    }

    public void ResetPercent()
    {
        currentPercent = 0f;
    }
}
