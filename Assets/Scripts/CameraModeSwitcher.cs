using UnityEngine;

public class CameraModeSwitcher : MonoBehaviour
{
    [Header("Camera Objects")]
    public GameObject thirdPersonCamObject;   // PlayerFollowCamera
    public GameObject firstPersonCamObject;   // PlayerFollowCamera (1)

    void Start()
    {
        // Default: góc nhìn thứ ba
        thirdPersonCamObject.SetActive(true);
        firstPersonCamObject.SetActive(false);
    }

    void Update()
    {
        // Giữ chuột phải -> bật FPS cam
        if (Input.GetMouseButtonDown(1))
        {
            thirdPersonCamObject.SetActive(false);
            firstPersonCamObject.SetActive(true);
        }

        // Nhả chuột phải -> bật TPS cam
        if (Input.GetMouseButtonUp(1))
        {
            firstPersonCamObject.SetActive(false);
            thirdPersonCamObject.SetActive(true);
        }
    }
}
