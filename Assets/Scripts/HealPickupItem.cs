using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealPickupItem : MonoBehaviour
{
    [Header("Heal Value")]
    public int healAmount = 50;

    [Header("Player Auto Assign")]
    public PlayerStats player;

    [Header("UI Auto Assign")]
    public Slider hpSlider;
    public TMP_Text hpText;

    private void Start()
    {
        // --------------------------
        // AUTO FIND PLAYER
        // --------------------------
        if (player == null)
            player = Object.FindFirstObjectByType<PlayerStats>();

        if (player == null)
            Debug.LogError("[HealPickupItem] Không tìm thấy PlayerStats trong scene!");

        // --------------------------
        // AUTO FIND HP SLIDER
        // --------------------------
        if (hpSlider == null)
        {
            Transform hpObj = GameObject.Find("Canvas")?.transform.Find("Thanh Máu");
            if (hpObj != null)
                hpSlider = hpObj.GetComponent<Slider>();
        }

        // --------------------------
        // AUTO FIND HP TEXT
        // --------------------------
        if (hpText == null)
        {
            Transform hpObj = GameObject.Find("Canvas")?.transform.Find("Máu (HP)");
            if (hpObj != null)
                hpText = hpObj.GetComponent<TMP_Text>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (player != null)
        {
            // Hồi máu cho player
            player.AddHP(healAmount);

            // Update UI HP nếu tìm thấy
            if (hpSlider != null)
                hpSlider.value = player.currentHP;

            if (hpText != null)
                hpText.text = $"{Mathf.FloorToInt(player.currentHP)} / {Mathf.FloorToInt(player.maxHP)} HP";
        }
        else
        {
            Debug.LogError("[HealPickupItem] PlayerStats NULL khi va chạm!");
        }

        Destroy(gameObject);
    }
}
