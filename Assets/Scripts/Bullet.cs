using UnityEngine;

public class BulletEnemy : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 5f;
    public float damage = 20f;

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
        if (!other.CompareTag("Player"))
            return;

        PlayerStats p = other.GetComponent<PlayerStats>();
        if (p != null)
            p.TakeDamage(damage);

        Destroy(gameObject);
    }
}
