using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("References")]
    public Transform firePoint;
    public GameObject bulletPrefab;
    public PlayerStats stats;
    public Animator anim;

    [Header("Fire Settings")]
    public float fireRate = 0.15f;
    private float fireTimer;

    private bool isHoldingFire = false;

    [Header("Audio Prefab")]
    public GameObject shootSFXPrefab;

    // ================================
    //   WEAPON TRANSFORM SETTINGS
    // ================================
    [Header("Weapon Transform")]
    public Transform weaponTransform;

    [Tooltip("Trạng thái nghỉ (Idle)")]
    public Vector3 idleLocalPos = new Vector3(0.17f, 1.029f, -0.326f);
    public Vector3 idleLocalRot = new Vector3(90f, 0f, 0f);

    [Tooltip("Trạng thái bắn (Fire)")]
    public Vector3 fireLocalPos = new Vector3(0.17f, 1.029f, 0.20f);
    public Vector3 fireLocalRot = new Vector3(0f, 0f, 0f);

    [Header("Weapon Transition Speed")]
    public float weaponLerpSpeed = 12f;   // tốc độ chuyển động mượt

    private bool weaponInFireState = false;

    private void Start()
    {
        if (stats == null)
            stats = GetComponent<PlayerStats>();

        if (weaponTransform != null)
        {
            weaponTransform.localPosition = idleLocalPos;
            weaponTransform.localRotation = Quaternion.Euler(idleLocalRot);
        }
    }

    private void Update()
    {
        HandleWeaponTransition();

        if (Input.GetMouseButton(0))
        {
            if (!isHoldingFire)
            {
                isHoldingFire = true;
                weaponInFireState = true;  // ★ chuyển sang trạng thái bắn
                LockFacing();
            }

            TryShoot();
        }

        if (Input.GetMouseButtonUp(0))
        {
            isHoldingFire = false;
            weaponInFireState = false; // ★ chuyển lại trạng thái Idle
            anim.SetBool("isShooting", false);
        }
    }

    // ============================================================
    // WEAPON TRANSITION — CHUYỂN ĐỘNG XOAY & POSITION MƯỢT
    // ============================================================
    private void HandleWeaponTransition()
    {
        if (weaponTransform == null)
            return;

        Vector3 targetPos = weaponInFireState ? fireLocalPos : idleLocalPos;
        Vector3 targetRot = weaponInFireState ? fireLocalRot : idleLocalRot;

        weaponTransform.localPosition = Vector3.Lerp(
            weaponTransform.localPosition,
            targetPos,
            Time.deltaTime * weaponLerpSpeed
        );

        weaponTransform.localRotation = Quaternion.Lerp(
            weaponTransform.localRotation,
            Quaternion.Euler(targetRot),
            Time.deltaTime * weaponLerpSpeed
        );
    }

    // ============================================================
    private void LockFacing()
    {
        Vector3 camForward = Camera.main.transform.forward;
        camForward.y = 0f;

        if (camForward.sqrMagnitude > 0.001f)
            transform.forward = camForward;

        anim.SetBool("isShooting", true);
    }

    private void TryShoot()
    {
        fireTimer += Time.deltaTime;
        if (fireTimer < fireRate) return;

        fireTimer = 0f;

        // Spawn bullet
        GameObject b = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        PlayerBullet pb = b.GetComponent<PlayerBullet>();
        if (pb != null)
        {
            pb.Setup(
                stats.damage,
                stats.critChance,
                stats.critMultiplier,
                stats.lifestealPercent,
                firePoint.forward
            );
        }

        // Play audio prefab
        if (shootSFXPrefab != null)
        {
            GameObject sfx = Instantiate(shootSFXPrefab, firePoint.position, Quaternion.identity);
            Destroy(sfx, 2f);
        }
    }
}
