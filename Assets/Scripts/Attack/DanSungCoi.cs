using UnityEngine;

public class DanSungCoi : MonoBehaviour
{
    [Header("Move")]
    public float speed = 10f;
    public float arcHeight = 5f;

    [Header("Explosion")]
    public GameObject damageZonePrefab; // INACTIVE PREFAB

    private Transform target;
    private Vector3 startPos;
    private Vector3 targetPos;

    private float travelTime;
    private float timer;
    private bool exploded = false;

    private int damage;
    private float critChance;

    public void Setup(Transform target, int damage, float critChance)
    {
        this.target = target;
        this.damage = damage;
        this.critChance = critChance;

        startPos = transform.position;
        targetPos = target != null ? target.position : startPos + transform.forward * 3f;

        travelTime = Vector3.Distance(startPos, targetPos) / speed;
        timer = 0f;
    }

    private void Update()
    {
        if (exploded || travelTime <= 0f) return;

        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / travelTime);

        Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
        pos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;

        transform.position = pos;

        if (t >= 1f)
            Explode();
    }

    private void Explode()
    {
        if (exploded) return;
        exploded = true;

        if (damageZonePrefab != null)
        {
            GameObject zone = Instantiate(damageZonePrefab);
            zone.transform.position = transform.position;
            zone.transform.rotation = Quaternion.identity;
            zone.SetActive(false);

            DanSungCoiDMG dmg = zone.GetComponent<DanSungCoiDMG>();
            if (dmg != null)
                dmg.Setup(damage, critChance);

            zone.SetActive(true);
        }

        Destroy(gameObject);
    }
}
