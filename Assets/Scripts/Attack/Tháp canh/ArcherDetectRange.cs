using UnityEngine;

public class ArcherDetectRange : MonoBehaviour
{
    public TowerArcher archer;

    private void OnTriggerEnter(Collider other)
    {
        archer.RegisterEnemy(other);
    }

    private void OnTriggerExit(Collider other)
    {
        archer.UnregisterEnemy(other);
    }
}
