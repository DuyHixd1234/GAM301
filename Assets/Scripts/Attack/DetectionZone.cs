using UnityEngine;

/// <summary>
/// Gắn lên 1 GameObject (prefab) có SphereCollider (isTrigger = true).
/// DetectionZone báo target về BowTower khi enemy vào/ra vùng.
/// IMPORTANT: script này KHÔNG tự add collider — bạn phải gán collider trên prefab.
/// </summary>
public class DetectionZone : MonoBehaviour
{
    [Tooltip("BowTower chủ sở hữu nhận callback (đặt tự động nếu BowTower gán DetectionZone).")]
    public BowTower tower;

    [Tooltip("Nếu đã có SphereCollider trên object, radius sẽ được áp dụng từ giá trị này (optional).")]
    public float radius = 6f;

    private SphereCollider sCol;

    private void Awake()
    {
        sCol = GetComponent<SphereCollider>();
        if (sCol == null)
        {
            Debug.LogWarning($"[DetectionZone] '{name}' không có SphereCollider. Vui lòng thêm 1 SphereCollider (isTrigger = true) trên object này.");
            return;
        }

        // ensure it's a trigger and optionally apply radius configured in inspector
        sCol.isTrigger = true;
        sCol.radius = radius;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;
        if (tower != null) tower.OnDetectionEnter(other.transform);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;
        if (tower != null) tower.OnDetectionExit(other.transform);
    }
}
