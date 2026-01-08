using UnityEngine;

public class CameraRootFollowCar : MonoBehaviour
{
    public Transform car;             // Free Racing Car
    public float followSmooth = 10f;  // cho đẹp, có thể để 20

    void LateUpdate()
    {
        // follow vị trí xe (KHÔNG xoay)
        transform.position = Vector3.Lerp(
            transform.position,
            car.position,
            Time.deltaTime * followSmooth
        );
    }
}
