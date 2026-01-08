using UnityEngine;
using TMPro;

public class EnemyDamagePopup : MonoBehaviour
{
    [Header("Damage Popups")]
    public TMP_Text[] dmgPopups;
    private int popupIndex = 0;

    [Tooltip("Thời gian chữ biến mất")]
    public float popupLifetime = 1.2f;

    // GỌI HÀM NÀY TỪ EnemyStats khi enemy bị mất máu
    public void ShowDamage(float damage)
    {
        if (dmgPopups == null || dmgPopups.Length == 0)
            return;

        TMP_Text popup = dmgPopups[popupIndex];
        popupIndex = (popupIndex + 1) % dmgPopups.Length;

        popup.text = $"-{damage}";
        popup.gameObject.SetActive(true);

        // Restart animation (optional)
        popup.transform.localScale = Vector3.one;
        popup.color = new Color(popup.color.r, popup.color.g, popup.color.b, 1f);

        StartCoroutine(HideAfterDelay(popup));
    }

    private System.Collections.IEnumerator HideAfterDelay(TMP_Text popup)
    {
        yield return new WaitForSeconds(popupLifetime);

        popup.gameObject.SetActive(false);
    }
}
