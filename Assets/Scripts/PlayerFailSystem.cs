using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CastleHealthSystem : MonoBehaviour
{
    [Header("Castle HP")]
    public int maxHP = 1000;
    public int currentHP;

    [Header("UI")]
    public Slider hpSlider;
    public TMP_Text hpText;
    public GameObject failPanel;

    // ==============================
    // DAMAGE POPUP (GIỐNG ENEMY)
    // ==============================
    [Header("Damage Popups")]
    public TMP_Text[] damagePopups;
    private int popupIndex = 0;
    public float popupLifetime = 1.2f;

    bool gameEnded = false;

    void Start()
    {
        currentHP = maxHP;
        UpdateUI();

        if (failPanel != null)
            failPanel.SetActive(false);

        // Tắt popup ban đầu
        if (damagePopups != null)
        {
            foreach (var p in damagePopups)
                if (p != null)
                    p.gameObject.SetActive(false);
        }
    }

    // ==============================
    // GỌI TỪ SCRIPT KHÁC ĐỂ TRỪ MÁU
    // ==============================
    public void TakeDamage(int damage)
    {
        if (gameEnded) return;

        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;

        ShowDamagePopup(damage);
        UpdateUI();

        if (currentHP == 0)
            TriggerFail();
    }

    // ==============================
    // HỒI MÁU
    // ==============================
    public void Heal(int amount)
    {
        if (gameEnded) return;

        currentHP += amount;
        if (currentHP > maxHP) currentHP = maxHP;

        UpdateUI();
    }

    // ==============================
    // DAMAGE POPUP
    // ==============================
    private void ShowDamagePopup(int dmg)
    {
        if (damagePopups == null || damagePopups.Length == 0) return;

        TMP_Text popup = damagePopups[popupIndex];
        popupIndex = (popupIndex + 1) % damagePopups.Length;

        popup.text = "-" + FormatNumber(dmg);
        popup.gameObject.SetActive(true);

        popup.transform.localScale = Vector3.one;
        popup.alpha = 1f;

        StartCoroutine(HidePopupAfterDelay(popup));
    }

    private IEnumerator HidePopupAfterDelay(TMP_Text popup)
    {
        yield return new WaitForSeconds(popupLifetime);
        if (popup != null)
            popup.gameObject.SetActive(false);
    }

    // ==============================
    void UpdateUI()
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }

        if (hpText != null)
        {
            hpText.text = currentHP + " / " + maxHP;
        }
    }

    // ==============================
    void TriggerFail()
    {
        if (gameEnded) return;
        gameEnded = true;

        Time.timeScale = 0f;

        if (failPanel != null)
            failPanel.SetActive(true);
    }

    // ==============================
    // FORMAT SỐ 10000 → 10 000
    // ==============================
    private string FormatNumber(int value)
    {
        return string.Format("{0:n0}", value).Replace(",", " ");
    }
}