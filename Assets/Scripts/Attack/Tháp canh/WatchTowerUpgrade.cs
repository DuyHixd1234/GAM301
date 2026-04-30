using UnityEngine;

public class WatchTowerUpgrade : MonoBehaviour
{
    public WatchTowerManager manager;

    [Header("Tower Count")]
    public int bonusTowerCount = 0;

    [Header("Tower Life Duration (+/- seconds)")]
    public float bonusLifeDuration = 0f;

    [Header("Cooldown (+/- seconds)")]
    public float bonusCooldown = 0f;

    [Header("Archer Damage Bonus (%)")]
    public float damageBonusPercent = 0f;

    private void OnEnable()
    {
        if (manager == null) return;

        manager.bonusTowerCount += bonusTowerCount;
        manager.bonusLifeDuration += bonusLifeDuration;
        manager.bonusCooldown += bonusCooldown;
        manager.archerDamageBonusPercent += damageBonusPercent;
    }

    private void OnDisable()
    {
        if (manager == null) return;

        manager.bonusTowerCount -= bonusTowerCount;
        manager.bonusLifeDuration -= bonusLifeDuration;
        manager.bonusCooldown -= bonusCooldown;
        manager.archerDamageBonusPercent -= damageBonusPercent;
    }
}
