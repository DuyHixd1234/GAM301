using UnityEngine;
using TMPro;

public class EnemyStats : MonoBehaviour
{
    [Header("HP")]
    public float maxHP = 500f;
    private float currentHP;

    // ================================
    // TỔNG DAMAGE CHUNG CHO TẤT CẢ ENEMY
    // ================================
    public static float totalDamageTaken = 0f;   // ★ KHÔNG RESET KHI TẠO ENEMY MỚI

    [Header("Total Damage Popup (cũ)")]
    public TMP_Text totalDamagePopup;

    [Header("Global Total Damage Display (NEW)")]
    public TMP_Text totalDamageDisplayA;  // ★ TMP 1
    public TMP_Text totalDamageDisplayB;  // ★ TMP 2

    // ================================
    // POPUP DAMAGE THƯỜNG
    // ================================
    [Header("Damage Popups (Normal)")]
    public TMP_Text[] normalDamagePopups;
    private int normalIndex = 0;

    // ================================
    // POPUP DAMAGE CHÍ MẠNG
    // ================================
    [Header("Damage Popups (Critical)")]
    public TMP_Text[] critDamagePopups;
    private int critIndex = 0;

    [Header("Popup Lifetime")]
    public float popupLifetime = 1.2f;

    // ================================
    // DROPS
    // ================================
    [Header("Drops (Always spawn)")]
    public GameObject[] guaranteedDrops;

    [System.Serializable]
    public class DropItem
    {
        public GameObject prefab;

        [Range(0f, 100f)]
        public float dropRate = 50f;

        public int minAmount = 1;
        public int maxAmount = 1;
    }

    [Header("Drops (Random chance)")]
    public DropItem[] randomDrops;

    private void Start()
    {
        currentHP = maxHP;

        if (totalDamagePopup != null)
            totalDamagePopup.gameObject.SetActive(false); // popup nhỏ cũ

        // 2 TMP display mới KHÔNG bị điều khiển active trong script này
        UpdateGlobalDamageDisplays();
    }

    // ============================================================
    //   NHẬN DAMAGE THƯỜNG
    // ============================================================
    public void TakeDamage(float dmg)
    {
        currentHP -= dmg;

        totalDamageTaken += dmg;

        ShowNormalDamagePopup(dmg);
        UpdateTotalDamagePopup();
        UpdateGlobalDamageDisplays();

        if (currentHP <= 0)
            Die();
    }

    public float GetCurrentHP()
    {
        return currentHP;
    }

    // ============================================================
    //   NHẬN DAMAGE CHÍ MẠNG
    // ============================================================
    public void TakeCritDamage(float dmg)
    {
        currentHP -= dmg;

        totalDamageTaken += dmg;

        ShowCritDamagePopup(dmg);
        UpdateTotalDamagePopup();
        UpdateGlobalDamageDisplays();

        if (currentHP <= 0)
            Die();
    }

    // ============================================================
    //   POPUP DAMAGE THƯỜNG
    // ============================================================
    private void ShowNormalDamagePopup(float dmg)
    {
        if (normalDamagePopups == null || normalDamagePopups.Length == 0) return;

        TMP_Text popup = normalDamagePopups[normalIndex];
        normalIndex = (normalIndex + 1) % normalDamagePopups.Length;

        popup.text = "-" + Mathf.FloorToInt(dmg);
        popup.gameObject.SetActive(true);

        popup.transform.localScale = Vector3.one;
        popup.alpha = 1f;

        StartCoroutine(HidePopupAfterDelay(popup));
    }

    // ============================================================
    //   POPUP DAMAGE CHÍ MẠNG
    // ============================================================
    private void ShowCritDamagePopup(float dmg)
    {
        if (critDamagePopups == null || critDamagePopups.Length == 0) return;

        TMP_Text popup = critDamagePopups[critIndex];
        critIndex = (critIndex + 1) % critDamagePopups.Length;

        popup.text = "-" + Mathf.FloorToInt(dmg);
        popup.gameObject.SetActive(true);

        popup.transform.localScale = Vector3.one;
        popup.alpha = 1f;

        StartCoroutine(HidePopupAfterDelay(popup));
    }

    // ============================================================
    //   POPUP TOTAL DAMAGE (cũ – tại enemy)
    // ============================================================
    private void UpdateTotalDamagePopup()
    {
        if (totalDamagePopup == null) return;

        totalDamagePopup.text = "Total: " + FormatNumber(totalDamageTaken);
        totalDamagePopup.gameObject.SetActive(true);
    }

    // ============================================================
    //   GLOBAL TOTAL DAMAGE DISPLAY (2 TMP mới)
    // ============================================================
    private void UpdateGlobalDamageDisplays()
    {
        string formatted = "Total Damage Dealt: " + FormatNumber(totalDamageTaken);

        if (totalDamageDisplayA != null)
            totalDamageDisplayA.text = formatted;

        if (totalDamageDisplayB != null)
            totalDamageDisplayB.text = formatted;
    }

    // ============================================================
    //   FORMAT SỐ: 12345678 → 12 345 678
    // ============================================================
    private string FormatNumber(float value)
    {
        return string.Format("{0:n0}", Mathf.FloorToInt(value))
                     .Replace(",", " "); // đổi dấu phẩy → dấu cách
    }

    private System.Collections.IEnumerator HidePopupAfterDelay(TMP_Text popup)
    {
        yield return new WaitForSeconds(popupLifetime);
        popup.gameObject.SetActive(false);
    }

    // ============================================================
    //   CHẾT → DROP
    // ============================================================
    private void Die()
    {
        Vector3 pos = transform.position;

        foreach (var obj in guaranteedDrops)
            Instantiate(obj, pos, Quaternion.identity);

        foreach (var drop in randomDrops)
        {
            if (drop.prefab == null) continue;

            if (Random.value <= drop.dropRate / 100f)
            {
                int amount = Random.Range(drop.minAmount, drop.maxAmount + 1);
                for (int i = 0; i < amount; i++)
                    Instantiate(drop.prefab, pos, Quaternion.identity);
            }
        }

        Destroy(gameObject);
    }
}
