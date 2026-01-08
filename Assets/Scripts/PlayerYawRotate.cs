using UnityEngine;

public class PlayerYawRotate : MonoBehaviour
{
    public GameObject fpCameraObject;   // PlayerFollowCamera (1)
    public float rotateSpeed = 150f;

    void Update()
    {
        // Chỉ chạy khi camera góc nhìn thứ nhất đang bật
        if (fpCameraObject != null && fpCameraObject.activeSelf)
        {
            float mouseX = Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;

            // Xoay nhân vật theo trục Y
            transform.Rotate(0f, mouseX, 0f);
        }
    }
}
