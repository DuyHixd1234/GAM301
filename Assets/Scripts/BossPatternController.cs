using System.Collections;
using UnityEngine;

public class SkeletonBossAttack : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator anim;

    [Header("Player Freeze (khi đánh xa)")]
    public Rigidbody playerRb;
    public MonoBehaviour playerMoveScript;
    private RigidbodyConstraints playerOriginalConstraints;

    [Header("Bullet")]
    public GameObject bossBulletPrefab;
    public Transform[] bulletSpawns = new Transform[7];

    [Header("Planes")]
    public GameObject meleePlane;
    public GameObject[] rangePlanes = new GameObject[7];

    [Header("Melee Settings")]
    public float meleeWarningTime = 2f;
    public float dashDuration = 0.5f;
    public float afterDashIdle = 3f;

    [Header("Ranged Settings")]
    public float laneWarningTime = 2f;
    public float delayBetweenRanged = 4f;
    public float delayAfterAllPhases = 5f;

    private bool isRunning = false;
    private bool bossFrozen = false;

    private void Start()
    {
        if (!player)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        if (!anim)
            anim = GetComponent<Animator>();

        if (playerRb)
            playerOriginalConstraints = playerRb.constraints;

        meleePlane.SetActive(false);
        foreach (var p in rangePlanes) p.SetActive(false);

        StartCoroutine(BossLoop());
    }

    private IEnumerator BossLoop()
    {
        isRunning = true;

        yield return new WaitForSeconds(1f);

        while (true)
        {
            yield return StartCoroutine(MeleeAttackPhase());
            yield return StartCoroutine(RangedAttackPhase());
        }
    }

    // ============================================================
    //                MELEE ATTACK PHASE
    // ============================================================
    private IEnumerator MeleeAttackPhase()
    {
        Vector3 targetPos = player.position;
        targetPos.y = transform.position.y;

        // Quay mặt 1 lần
        RotateTo(targetPos);

        // SHOW PLANE + freeze boss (logic)
        meleePlane.SetActive(true);
        bossFrozen = true;

        if (anim) anim.SetTrigger("MeleePrepare");

        yield return new WaitForSeconds(meleeWarningTime);

        // Hide plane → allow dash
        meleePlane.SetActive(false);
        bossFrozen = false;

        // DASH
        if (anim) anim.SetTrigger("Dash");

        Vector3 startPos = transform.position;
        float t = 0f;

        while (t < dashDuration)
        {
            t += Time.deltaTime;
            float lerp = t / dashDuration;
            transform.position = Vector3.Lerp(startPos, targetPos, lerp);
            yield return null;
        }

        transform.position = targetPos;

        yield return new WaitForSeconds(afterDashIdle);
    }

    // ============================================================
    //                RANGED ATTACK PHASE
    // ============================================================
    private IEnumerator RangedAttackPhase()
    {
        FreezePlayer(true);

        int[] p1 = { 0 };
        int[] p2 = { 0, 1, 2 };
        int[] p3 = { 0, 1, 2, 3, 4 };
        int[] p4 = { 0, 1, 2, 3, 4, 5, 6 };

        yield return StartCoroutine(RangedSinglePhase(p1));
        yield return new WaitForSeconds(delayBetweenRanged);

        yield return StartCoroutine(RangedSinglePhase(p2));
        yield return new WaitForSeconds(delayBetweenRanged);

        yield return StartCoroutine(RangedSinglePhase(p3));
        yield return new WaitForSeconds(delayBetweenRanged);

        yield return StartCoroutine(RangedSinglePhase(p4));
        yield return new WaitForSeconds(delayAfterAllPhases);

        FreezePlayer(false);
    }

    private IEnumerator RangedSinglePhase(int[] lanes)
    {
        // Cho phép Boss xoay → xoay về player
        bossFrozen = false;
        RotateTo(player.position);

        // Khi plane bật → khóa boss
        bossFrozen = true;

        // Bật plane cảnh báo
        foreach (int i in lanes)
            rangePlanes[i].SetActive(true);

        yield return new WaitForSeconds(laneWarningTime);

        // SHOOT
        if (anim) anim.SetTrigger("Shoot");

        foreach (int i in lanes)
        {
            Transform spawn = bulletSpawns[i];
            if (spawn)
            {
                Vector3 spawnPos = spawn.position + spawn.forward * 0.3f;
                Instantiate(bossBulletPrefab, spawnPos, spawn.rotation);
            }
        }

        // Tắt plane
        foreach (int i in lanes)
            rangePlanes[i].SetActive(false);

        // Bỏ frozen để chuẩn bị phase mới
        bossFrozen = false;
    }

    // ============================================================
    //                     HELPER FUNCTIONS
    // ============================================================

    private void RotateTo(Vector3 target)
    {
        if (bossFrozen) return;

        Vector3 dir = target - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(dir.normalized);
    }

    private void FreezePlayer(bool freeze)
    {
        if (!playerRb) return;

        if (freeze)
        {
            playerRb.constraints =
                RigidbodyConstraints.FreezePosition |
                RigidbodyConstraints.FreezeRotationX |
                RigidbodyConstraints.FreezeRotationZ;
        }
        else
        {
            playerRb.constraints = playerOriginalConstraints;
        }

        if (playerMoveScript)
            playerMoveScript.enabled = !freeze;
    }

    private void Update()
    {
        // Chỉ xoay boss khi không freeze
        if (!bossFrozen && player)
        {
            // nhưng KHÔNG auto rotate (chỉ rotate khi vào phase)
        }
    }
}
