using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NewPickupItem : MonoBehaviour
{
    [Header("EXP Value")]
    public int amount = 1;

    [Header("Fly To UI Target (Assign in Inspector)")]
    public RectTransform expTargetUI;   // Kéo object UI (vị trí slider EXP) vào đây

    [Header("References (Auto Find)")]
    public EXPLevelSystem expSystem;

    [Header("Fly Settings")]
    public float flySpeed = 1200f;      // tốc độ bay trên canvas
    public float destroyDistance = 20f; // khoảng cách coi như đã tới nơi

    private RectTransform rectTransform;
    private Canvas canvas;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        if (expSystem == null)
            expSystem = Object.FindFirstObjectByType<EXPLevelSystem>();

        canvas = GetComponentInParent<Canvas>();

        if (canvas == null)
          //  Debug.LogError("EXP Pickup phải nằm trong Canvas!");

        if (expTargetUI == null)
          //  Debug.LogError("Chưa gán expTargetUI cho EXP Pickup!");

        // Bắt đầu bay
        StartCoroutine(FlyToTarget());
    }

    System.Collections.IEnumerator FlyToTarget()
    {
        while (expTargetUI != null)
        {
            Vector3 dir = (expTargetUI.position - rectTransform.position).normalized;
            rectTransform.position += dir * flySpeed * Time.deltaTime;

            if (Vector3.Distance(rectTransform.position, expTargetUI.position) <= destroyDistance)
                break;

            yield return null;
        }

        // ĐẾN NƠI → CỘNG EXP
        if (expSystem != null)
            expSystem.AddEXP(amount);

        Destroy(gameObject);
    }
}
