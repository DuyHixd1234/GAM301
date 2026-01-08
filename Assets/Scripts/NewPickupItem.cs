using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NewPickupItem : MonoBehaviour
{
    [Header("Type")]
    public bool isHP;
    public bool isEXP;

    [Header("Values")]
    public int amount = 1;

    [Header("Player / EXP (Auto Assign)")]
    public PlayerStats player;
    public EXPLevelSystem expSystem;

    [Header("UI (Auto Assign)")]
    public Slider hpSlider;
    public TMP_Text hpText;
    public Slider expSlider;
    public TMP_Text expText;

    private void Start()
    {
        // --------------------------
        // AUTO FIND PLAYER
        // --------------------------
        if (player == null)
            player = Object.FindFirstObjectByType<PlayerStats>();

        if (player == null)
            Debug.LogError("[NewPickupItem] Không tìm thấy PlayerStats trong scene!");

        // --------------------------
        // AUTO FIND EXP SYSTEM
        // --------------------------
        if (expSystem == null)
            expSystem = Object.FindFirstObjectByType<EXPLevelSystem>();

        if (expSystem == null)
            Debug.LogError("[NewPickupItem] Không tìm thấy EXPLevelSystem trong scene!");

        // --------------------------
        // AUTO FIND UI
        // --------------------------

        // HP SLIDER + TEXT
        if (hpSlider == null)
        {
            Transform hpObj = GameObject.Find("Canvas")?.transform.Find("Thanh Máu");
            if (hpObj != null) hpSlider = hpObj.GetComponent<Slider>();
        }

        if (hpText == null)
        {
            Transform hpObj = GameObject.Find("Canvas")?.transform.Find("Mặt máu");
            if (hpObj != null) hpText = hpObj.GetComponent<TMP_Text>();
        }

        // EXP SLIDER + TEXT
        if (expSlider == null)
        {
            Transform expObj = GameObject.Find("Canvas")?.transform.Find("Thanh Exp");
            if (expObj != null) expSlider = expObj.GetComponent<Slider>();
        }

        if (expText == null)
        {
            Transform expObj = GameObject.Find("Canvas")?.transform.Find("Kinh nghiệm (Exp)");
            if (expObj != null) expText = expObj.GetComponent<TMP_Text>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // ================= HP ==================
        if (isHP && player != null)
        {
            player.AddHP(amount);

            if (hpSlider != null)
                hpSlider.value = player.currentHP;

            if (hpText != null)
                hpText.text = $"{Mathf.FloorToInt(player.currentHP)} / {Mathf.FloorToInt(player.maxHP)} HP";
        }

        // ================= EXP =================
        if (isEXP && expSystem != null)
        {
            expSystem.AddEXP(amount);

            if (expSlider != null)
                expSlider.value = expSystem.currentEXP;

            if (expText != null)
                expText.text = $"{expSystem.currentEXP} / {expSystem.expRequired} EXP";

            if (player != null)
                player.currentEXP = expSystem.currentEXP;
        }

        Destroy(gameObject);
    }
}
