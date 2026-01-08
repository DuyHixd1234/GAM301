using UnityEngine;

public class WheelPositionRotate : MonoBehaviour
{
    public float rotateSpeed = 300f;
    public float movementThreshold = 0.0005f; // độ nhạy

    private Vector3 lastPos;

    private void Start()
    {
        lastPos = transform.position;
    }

    private void Update()
    {
        float movement = (transform.position - lastPos).sqrMagnitude;

        // cập nhật lastPos trước
        lastPos = transform.position;

        // nếu di chuyển > threshold → xoay
        if (movement > movementThreshold)
        {
            transform.Rotate(Vector3.right * rotateSpeed * Time.deltaTime, Space.Self);
        }
    }
}
