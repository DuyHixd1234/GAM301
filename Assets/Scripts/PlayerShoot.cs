using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [Header("References")]
    public Transform firePoint;          // vị trí spawn đạn
    public Camera cam;                   // MainCamera

    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public float fireRate = 0.12f;       // tốc độ bắn (giữ chuột)
    private float fireTimer = 0f;

    private bool isHoldingFire = false;

    void Update()
    {
        // Nhấn giữ nút trái chuột
        if (Input.GetMouseButtonDown(0))
            isHoldingFire = true;

        if (Input.GetMouseButtonUp(0))
            isHoldingFire = false;

        if (isHoldingFire)
        {
            fireTimer += Time.deltaTime;
            if (fireTimer >= fireRate)
            {
                fireTimer = 0f;
                Shoot();
            }
        }
    }

    void Shoot()
    {
        // hướng bắn = hướng mà camera đang nhìn
        Vector3 shootDir = cam.transform.forward;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(shootDir));

        // nếu viên đạn có script tự bay
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity = shootDir * 40f;    // tốc độ đạn
    }
}
