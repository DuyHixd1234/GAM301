using UnityEngine;

public class BowTowerUpgrade : MonoBehaviour
{
    public BowTower tower;

    [Header("Upgrade Damage (percentage)")]
    [Tooltip("Percentage of the tower's base damage to add. 50 = +50% of baseDamage.")]
    [Range(0f, 1000f)]
    public float addDamagePercent = 0f;

    [Range(0f, 100f)] public float addCritChance = 0f;

    [Header("Upgrade Fire")]
    public bool forceSpawnFireOnImpact = false;
    public int addFireDPS = 0;
    public float addFireLifeTime = 0f;

    // internal bookkeeping so we apply/remove exactly what we added
    private int appliedDamageDelta = 0;
    private bool applied = false;

    private void OnEnable()
    {
        if (tower == null || applied) return;

        // Ensure tower has a defined baseDamage. BowTower.Awake synchronizes damage/baseDamage.
        int baseD = Mathf.Max(0, tower.baseDamage);

        // compute integer delta from percentage of baseDamage
        appliedDamageDelta = Mathf.RoundToInt(baseD * (addDamagePercent / 100f));

        tower.damage += appliedDamageDelta;
        tower.critChance += addCritChance;

        tower.fireDamagePerSecond += addFireDPS;
        tower.fireLifeTime += addFireLifeTime;

        if (forceSpawnFireOnImpact)
            tower.forceFireCount++;

        applied = true;
    }

    private void OnDisable()
    {
        if (tower == null || !applied) return;

        tower.damage -= appliedDamageDelta;
        tower.critChance -= addCritChance;

        tower.fireDamagePerSecond -= addFireDPS;
        tower.fireLifeTime -= addFireLifeTime;

        if (forceSpawnFireOnImpact)
            tower.forceFireCount = Mathf.Max(0, tower.forceFireCount - 1);

        // reset bookkeeping
        appliedDamageDelta = 0;
        applied = false;
    }
}