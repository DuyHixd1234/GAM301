using UnityEngine;

public class CameraYawOnly : MonoBehaviour
{
    public float sensitivity = 150f;

    private float yaw;

    void Start()
    {
        yaw = transform.eulerAngles.y;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;

        // Chỉ xoay ngang
        yaw += mouseX;

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}
