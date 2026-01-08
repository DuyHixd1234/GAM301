using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

public class CameraSwitch : MonoBehaviour
{
    public CinemachineCamera thirdPersonCam;
    public CinemachineCamera firstPersonCam;

    private bool rightMouseHeld = false;

    void Start()
    {
        thirdPersonCam.Priority = 20;
        firstPersonCam.Priority = 0;
    }

    void Update()
    {
        bool isDown = Mouse.current.rightButton.isPressed;

        // Khi nhấn xuống
        if (isDown && !rightMouseHeld)
        {
            rightMouseHeld = true;
            SwitchToFirstPerson();
        }

        // Khi thả ra
        if (!isDown && rightMouseHeld)
        {
            rightMouseHeld = false;
            SwitchToThirdPerson();
        }
    }

    void SwitchToFirstPerson()
    {
        firstPersonCam.Priority = 30;
        thirdPersonCam.Priority = 0;
    }

    void SwitchToThirdPerson()
    {
        thirdPersonCam.Priority = 30;
        firstPersonCam.Priority = 0;
    }
}
