using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovementWithCamera : MonoBehaviour
{
    [Header("References")]
    public Transform cameraPivot;     // Con của CameraRoot
    public CinemachineCamera cineCam;

    [Header("Movement Settings")]
    public float moveSpeed = 20f;
    public float turnSpeed = 120f;

    [Header("Camera Settings")]
    public float mouseSensitivity = 2f;
    public float pitchLimit = 80f;

    private Rigidbody rb;
    private PlayerInput playerInput;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private float yaw;
    private float pitch;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        playerInput = GetComponent<PlayerInput>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        var map = playerInput.actions;

        map["Move"].performed += OnMove;
        map["Move"].canceled += OnMove;

        map["Look"].performed += OnLook;
        map["Look"].canceled += OnLook;
    }

    private void OnDisable()
    {
        var map = playerInput.actions;

        map["Move"].performed -= OnMove;
        map["Move"].canceled -= OnMove;

        map["Look"].performed -= OnLook;
        map["Look"].canceled -= OnLook;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    private void OnLook(InputAction.CallbackContext ctx)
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
        yaw += lookInput.x * mouseSensitivity;
        pitch -= lookInput.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);

        cameraPivot.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
