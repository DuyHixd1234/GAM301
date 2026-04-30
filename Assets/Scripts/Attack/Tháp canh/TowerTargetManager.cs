using System.Collections.Generic;
using UnityEngine;

public class TowerTargetManager : MonoBehaviour
{
    private List<Transform> reservedTargets = new List<Transform>();

    public bool TryReserveTarget(Transform enemy)
    {
        if (enemy == null) return false;
        if (reservedTargets.Contains(enemy)) return false;

        reservedTargets.Add(enemy);
        return true;
    }

    public void ReleaseTarget(Transform enemy)
    {
        if (enemy == null) return;
        reservedTargets.Remove(enemy);
    }

    public bool IsTargetReserved(Transform enemy)
    {
        return reservedTargets.Contains(enemy);
    }

    private void Update()
    {
        // Dọn target chết
        reservedTargets.RemoveAll(e => e == null);
    }
}
