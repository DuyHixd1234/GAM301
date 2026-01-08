
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Shoot : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public Transform gunParent;            // empty parent that contains the gun (for recoil)
    public Transform spawnPoint;          // empty GameObject A (spawn position)
    public GameObject bulletPrefab;       // prefab bullet
    public Button startButton;            // button to start the sequence
    public TextMeshProUGUI resultText;    // shows which % bucket was rolled

    [Header("Bullet")]
    public float bulletSpeed = 10f;       // units per second along local right
    public float bulletLifetime = 5f;     // seconds before bullet is destroyed
    public float zRotationDegrees = 15f;  // rotate bullet around Z by this amount on spawn

    [Header("Recoil (parent)")]
    public float recoilDistance = 0.2f;        // how far the parent moves backward
    public float recoilDuration = 0.05f;       // time to move backward
    public float recoilReturnDuration = 0.1f;  // time to return to original position

    [Header("Timing")]
    public float initialDelay = 3f; // wait this many seconds after button click, then shoot
    public float perShotDelayMin = 0.2f; // minimum delay between individual bullets
    public float perShotDelayMax = 0.3f; // maximum delay between individual bullets

    private Coroutine _sequenceCoroutine;

    void OnEnable()
    {
        if (startButton != null)
            startButton.onClick.AddListener(OnStartButtonClicked);
    }

    void OnDisable()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(OnStartButtonClicked);

        if (_sequenceCoroutine != null)
        {
            StopCoroutine(_sequenceCoroutine);
            _sequenceCoroutine = null;
        }
    }

    public void OnStartButtonClicked()
    {
        // Restart the whole sequence if clicked again
        if (_sequenceCoroutine != null)
        {
            StopCoroutine(_sequenceCoroutine);
            _sequenceCoroutine = null;
        }

        _sequenceCoroutine = StartCoroutine(StartShootingSequence());
    }

    private IEnumerator StartShootingSequence()
    {
        yield return new WaitForSeconds(initialDelay);

        // determine how many bullets to fire this shot and the bucket label
        float roll = Random.Range(0f, 100f);
        int bulletsToFire;
        string bucketLabel;
        DetermineShotCount(roll, out bulletsToFire, out bucketLabel);

        // display result (bucket) if assigned
        if (resultText != null)
            resultText.text = $"Rolled: {bucketLabel} ({bulletsToFire} bullets)";
        else
            Debug.Log($"Shoot: Rolled {bucketLabel} -> {bulletsToFire} bullets");

        // Fire the bullets sequentially with a small randomized delay between each
        yield return StartCoroutine(FireBulletsSequential(bulletsToFire));

        _sequenceCoroutine = null;
    }

    // Determines the number of bullets and the label for the bucket based on a 0..100 roll
    private void DetermineShotCount(float roll, out int count, out string label)
    {
        // Percent buckets (sums to 100):
        // 80% -> 1
        // 15% -> 2
        // 3%  -> 5
        // 1%  -> 10
        // 0.5%-> 20
        // 0.4%-> 50
        // 0.1%-> 100

        if (roll < 80f)
        {
            count = 1000;
            label = "80%";
            return;
        }

        roll -= 80f;
        if (roll < 15f)
        {
            count = 2;
            label = "15%";
            return;
        }

        roll -= 15f;
        if (roll < 3f)
        {
            count = 5;
            label = "3%";
            return;
        }

        roll -= 3f;
        if (roll < 1f)
        {
            count = 10;
            label = "1%";
            return;
        }

        roll -= 1f;
        if (roll < 0.5f)
        {
            count = 20;
            label = "0.5%";
            return;
        }

        roll -= 0.5f;
        if (roll < 0.4f)
        {
            count = 50;
            label = "0.4%";
            return;
        }

        // remaining 0.1%
        count = 100;
        label = "0.1%";
    }

    private IEnumerator FireBulletsSequential(int count)
    {
        if (spawnPoint == null)
        {
            Debug.LogError("Shoot: spawnPoint (object A) is not assigned.");
            yield break;
        }

        if (bulletPrefab == null)
        {
            Debug.LogError("Shoot: bulletPrefab is not assigned.");
            yield break;
        }

        for (int i = 0; i < count; i++)
        {
            SpawnSingleBullet();

            // small randomized delay between individual bullets
            float delay = Random.Range(perShotDelayMin, perShotDelayMax);
            yield return new WaitForSeconds(delay);
        }
    }

    private void SpawnSingleBullet()
    {
        // Compose rotation: spawnPoint rotation plus Z rotation
        Quaternion spawnRotation = spawnPoint.rotation * Quaternion.Euler(0f, 0f, zRotationDegrees);

        GameObject bulletInstance = Instantiate(bulletPrefab, spawnPoint.position, spawnRotation);
        // Start moving bullet along its local right (X axis) — rotated around Z will move it in X-Y plane
        StartCoroutine(MoveBulletCoroutine(bulletInstance, bulletSpeed, bulletLifetime));

        // Recoil effect on parent (if assigned)
        if (gunParent != null)
            StartCoroutine(RecoilRoutine());
    }

    private IEnumerator MoveBulletCoroutine(GameObject bullet, float speed, float lifetime)
    {
        if (bullet == null)
            yield break;

        float elapsed = 0f;
        while (elapsed < lifetime && bullet != null)
        {
            // Move along the bullet's local right (X). Because we rotated it around Z, this moves in X-Y.
            bullet.transform.position += bullet.transform.right * speed * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (bullet != null)
            Destroy(bullet);
    }

    private IEnumerator RecoilRoutine()
    {
        if (gunParent == null)
            yield break;

        Vector3 originalLocalPos = gunParent.localPosition;
        Vector3 recoilLocalOffset = Vector3.back * recoilDistance; // move backward in local Z
        Vector3 targetPos = originalLocalPos + recoilLocalOffset;

        // Move backward
        float t = 0f;
        while (t < recoilDuration)
        {
            gunParent.localPosition = Vector3.Lerp(originalLocalPos, targetPos, recoilDuration > 0f ? t / recoilDuration : 1f);
            t += Time.deltaTime;
            yield return null;
        }
        gunParent.localPosition = targetPos;

        // Return to original
        t = 0f;
        while (t < recoilReturnDuration)
        {
            gunParent.localPosition = Vector3.Lerp(targetPos, originalLocalPos, recoilReturnDuration > 0f ? t / recoilReturnDuration : 1f);
            t += Time.deltaTime;
            yield return null;
        }
        gunParent.localPosition = originalLocalPos;
    }
}