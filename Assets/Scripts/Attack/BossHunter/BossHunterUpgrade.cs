using UnityEngine;

public class BossHunterUpgrade : MonoBehaviour
{
    public BossHunter bossHunter;

    [Header("Arrow Count")]
    public int extraArrowCount = 0;

    [Header("Damage (%)")]
    public int damageBonusPercent = 0;

    [Header("Crit (%)")]
    public float critBonusPercent = 0f;

    [Header("Cooldown (%)")]
    public int cooldownBonusPercent = 0;

    private void OnEnable()
    {
        if (bossHunter == null) return;

        bossHunter.extraArrowCount += extraArrowCount;
        bossHunter.damageBonusPercent += damageBonusPercent;
        bossHunter.critBonusPercent += critBonusPercent;
        bossHunter.cooldownBonusPercent += cooldownBonusPercent;
    }

    private void OnDisable()
    {
        if (bossHunter == null) return;

        bossHunter.extraArrowCount -= extraArrowCount;
        bossHunter.damageBonusPercent -= damageBonusPercent;
        bossHunter.critBonusPercent -= critBonusPercent;
        bossHunter.cooldownBonusPercent -= cooldownBonusPercent;
    }
}
