using UnityEngine;

public class SungCoiUpgrade : MonoBehaviour
{
    public SungCoi sungCoi;

    public int extraShots = 0;
    public int damageBonusPercent = 0;
    public int cooldownBonusPercent = 0;
    public float critBonusPercent = 0f;

    private void OnEnable()
    {
        if (sungCoi == null) return;

        sungCoi.extraShots += extraShots;
        sungCoi.damageBonusPercent += damageBonusPercent;
        sungCoi.cooldownBonusPercent += cooldownBonusPercent;
        sungCoi.critBonusPercent += critBonusPercent;
    }

    private void OnDisable()
    {
        if (sungCoi == null) return;

        sungCoi.extraShots -= extraShots;
        sungCoi.damageBonusPercent -= damageBonusPercent;
        sungCoi.cooldownBonusPercent -= cooldownBonusPercent;
        sungCoi.critBonusPercent -= critBonusPercent;
    }
}
