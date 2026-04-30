using UnityEngine;

public class BulletEnemy : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 5f;
    public int damage = 20;

    public Transform targetPoint;

    private Vector3 direction;

    private void Start()
    {
        if (targetPoint == null)
        {
            Destroy(gameObject);
            return;
        }

        direction = (targetPoint.position - transform.position).normalized;

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Đạn chỉ gây damage lên Castle
        CastleHealthSystem castle = other.GetComponent<CastleHealthSystem>();
        if (castle == null) return;

        castle.TakeDamage(damage);
        Destroy(gameObject);
    }
}
