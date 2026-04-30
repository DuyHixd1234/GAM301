using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovementWithCamera : MonoBehaviour
{
    [Header("References")]
    public Transform cameraPivot;
    public CinemachineCamera cineCam;

    [Header("Movement Settings")]
    public float moveSpeed = 20f;
    public float turnSpeed = 120f;

    [Header("Camera Settings")]
    public float mouseSensitivity = 2f;
    public float pitchLimit = 80f;

    private Rigidbody rb;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private float yaw;
    private float pitch;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // 🔥 ĐƯỢC PLAYERINPUT GỌI TỰ ĐỘNG
    public void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    // 🔥 ĐƯỢC PLAYERINPUT GỌI TỰ ĐỘNG
    public void OnLook(InputAction.CallbackContext ctx)
    {
        lookInput = ctx.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void LateUpdate()
    {
        HandleCameraRotation();
    }

    private void HandleMovement()
    {
        Vector3 forwardMove = transform.forward * moveInput.y * moveSpeed;

        rb.linearVelocity = new Vector3(
            forwardMove.x,
            rb.linearVelocity.y,
            forwardMove.z
        );

        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            float turn = moveInput.x * turnSpeed * Time.fixedDeltaTime;
            transform.Rotate(0f, turn, 0f);
        }
    }

    private void HandleCameraRotation()
    {
        yaw   += lookInput.x * mouseSensitivity;
        pitch -= lookInput.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);

        cameraPivot.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
