using UnityEngine;

public class WindMageUpgrade : MonoBehaviour
{
    public WindMage mage;

    public int bonusDamage = 0;
    public float bonusCritChance = 0f;
    public int bonusTornadoCount = 0;
    public float bonusDuration = 0f;
    public float bonusMoveSpeed = 0f;
    public float bonusCooldown = 0f;

    private void OnEnable()
    {
        mage.bonusDamage += bonusDamage;
        mage.bonusCritChance += bonusCritChance;
        mage.bonusTornadoCount += bonusTornadoCount;
        mage.bonusDuration += bonusDuration;
        mage.bonusMoveSpeed += bonusMoveSpeed;
        mage.bonusCooldown += bonusCooldown;
    }

    private void OnDisable()
    {
        mage.bonusDamage -= bonusDamage;
        mage.bonusCritChance -= bonusCritChance;
        mage.bonusTornadoCount -= bonusTornadoCount;
        mage.bonusDuration -= bonusDuration;
        mage.bonusMoveSpeed -= bonusMoveSpeed;
        mage.bonusCooldown -= bonusCooldown;
    }
}
