using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public Transform player;
    public Transform playerTargetPoint;   // EMPTY để hướng đạn
    public Transform firePoint;           // miệng bắn
    public GameObject bulletPrefab;
    public Animator anim;

    [Header("Attack Settings")]
    public float fireRate = 1f;
    private float fireCooldown = 0f;

    private bool playerInRange = false;

    [Header("Detection")]
    public Collider detectionSphere;  // Sphere trigger

    private void Start()
    {
        if (!agent) agent = GetComponent<NavMeshAgent>();
        if (!anim) anim = GetComponent<Animator>();

        if (detectionSphere) detectionSphere.isTrigger = true;

        fireCooldown = 0f;
    }

    private void Update()
    {
        if (!player) return;

        if (!playerInRange) Chase();
        else Attack();
    }

    private void Chase()
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);

        anim.SetBool("isWalking", true);
        anim.SetBool("isAttacking", false);
    }

    private void Attack()
    {
        agent.isStopped = true;

        anim.SetBool("isWalking", false);
        anim.SetBool("isAttacking", true);

        RotateTowardsPlayer();

        if (fireCooldown > 0f)
        {
            fireCooldown -= Time.deltaTime;
            return;
        }

        FireBullet();
        fireCooldown = fireRate;
    }

    private void RotateTowardsPlayer()
    {
        Vector3 dir = (player.position - transform.position).normalized;
        dir.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 8f);
    }

    private void FireBullet()
    {
        Vector3 spawnPos = firePoint.position + firePoint.forward * 0.3f;

        GameObject b = Instantiate(bulletPrefab, spawnPos, firePoint.rotation);

        BulletEnemy bullet = b.GetComponent<BulletEnemy>();
        if (bullet != null)
            bullet.targetPoint = playerTargetPoint;

    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) playerInRange = false;
    }
}
