using UnityEngine;

// G?n vào child GameObject có SphereCollider (Is Trigger)
// Script này ch? gi? vai trò ??nh danh vùng c?m.
// Không qu?n lý enemy list n?a.

[RequireComponent(typeof(SphereCollider))]
public class NearExclusionZone : MonoBehaviour
{
    private void Awake()
    {
        SphereCollider col = GetComponent<SphereCollider>();
        col.isTrigger = true;
    }
}
