using UnityEngine;

public class ArcherUpgrade : MonoBehaviour
{
    public Archer archer;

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
        if (archer == null) return;

        archer.extraArrowCount += extraArrowCount;
        archer.damageBonusPercent += damageBonusPercent;
        archer.critBonusPercent += critBonusPercent;
        archer.cooldownBonusPercent += cooldownBonusPercent;
    }

    private void OnDisable()
    {
        if (archer == null) return;

        archer.extraArrowCount -= extraArrowCount;
        archer.damageBonusPercent -= damageBonusPercent;
        archer.critBonusPercent -= critBonusPercent;
        archer.cooldownBonusPercent -= cooldownBonusPercent;
    }
}
