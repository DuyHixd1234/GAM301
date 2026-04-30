using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
    
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public Transform cameraPivot;          // Pivot để xoay camera
    public CinemachineCamera cineCam;      // Nếu đang dùng Cinemachine (có cũng được, không cũng được)

    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float rotationSmoothSpeed = 10f;    // Tốc độ xoay mượt

    [Header("Camera Settings")]
    public float mouseSensitivity = 2f;
    public float pitchLimit = 80f;

    [Header("Input Actions")]
    public InputAction lookAction;


    private Rigidbody rb;
    private PlayerInput playerInput;

    // Trạng thái xoay camera
    private Vector2 lookInput;
    private float yaw;      // quay ngang của camera
    private float pitch;    // ngẩng / cúi

    // Hướng di chuyển đang muốn đi (theo world)
    private int verticalDir = 0;   //  1 = Bắc (W), -1 = Nam (S), 0 = đứng
    private int horizontalDir = 0; //  1 = Đông (D), -1 = Tây (A), 0 = đứng

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ; // không cho nghiêng vì dốc
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        playerInput = GetComponent<PlayerInput>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        if (lookAction != null)
        {
            lookAction.Enable();
            lookAction.performed += OnLook;
            lookAction.canceled += OnLook;
        }
    }

    private void OnDisable()
    {
        if (lookAction != null)
        {
            lookAction.performed -= OnLook;
            lookAction.canceled -= OnLook;
            lookAction.Disable();
        }
    }


    private void OnLook(InputAction.CallbackContext ctx)
    {
        lookInput = ctx.ReadValue<Vector2>();
    }

    private void Update()
    {
        ReadKeyboardInput();   // đọc W/S/A/D, xử lý ưu tiên phím nhấn trước
    }

    private void FixedUpdate()
    {
        HandleMovement();      // di chuyển & xoay nhân vật
    }

    private void LateUpdate()
    {
        HandleCameraRotation(); // xoay camera bằng chuột
    }

    // =========================================================
    // INPUT W/S/A/D THEO YÊU CẦU
    // =========================================================
    private void ReadKeyboardInput()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        bool w = kb.wKey.isPressed;
        bool s = kb.sKey.isPressed;
        bool a = kb.aKey.isPressed;
        bool d = kb.dKey.isPressed;

        // --------- TRỤC DỌC: W & S ----------
        if (verticalDir == 0)
        {
            // Chưa có hướng dọc → nhận phím đang giữ
            if (w && !s) verticalDir = 1;        // Bắc
            else if (s && !w) verticalDir = -1;  // Nam
        }
        else if (verticalDir == 1) // đang đi Bắc (W)
        {
            if (!w) // W thả ra
            {
                if (s) verticalDir = -1; // nếu S đang giữ → chuyển sang Nam
                else verticalDir = 0;
            }
            // nếu vẫn giữ W, dù bấm thêm S cũng không đổi (S vô hiệu)
        }
        else if (verticalDir == -1) // đang đi Nam (S)
        {
            if (!s)
            {
                if (w) verticalDir = 1;
                else verticalDir = 0;
            }
            // giữ S, bấm thêm W cũng không đổi (W vô hiệu)
        }

        // --------- TRỤC NGANG: A & D ----------
        if (horizontalDir == 0)
        {
            if (d && !a) horizontalDir = 1;        // Đông
            else if (a && !d) horizontalDir = -1;  // Tây
        }
        else if (horizontalDir == 1) // đang đi Đông (D)
        {
            if (!d)
            {
                if (a) horizontalDir = -1;
                else horizontalDir = 0;
            }
        }
        else if (horizontalDir == -1) // đang đi Tây (A)
        {
            if (!a)
            {
                if (d) horizontalDir = 1;
                else horizontalDir = 0;
            }
        }
    }

    // =========================================================
    // DI CHUYỂN & XOAY NHÂN VẬT
    // =========================================================
    private void HandleMovement()
    {
        // Định nghĩa trục thế giới:
        // Bắc = +Z, Nam = -Z, Đông = +X, Tây = -X
        Vector3 moveDir = Vector3.zero;

        if (verticalDir == 1) moveDir += Vector3.forward;  // Bắc (W)
        else if (verticalDir == -1) moveDir += Vector3.back;     // Nam (S)

        if (horizontalDir == 1) moveDir += Vector3.right;  // Đông (D)
        else if (horizontalDir == -1) moveDir += Vector3.left;   // Tây (A)

        if (moveDir.sqrMagnitude > 0.001f)
        {
            moveDir.Normalize();

            // Xoay nhân vật mượt theo hướng di chuyển (không liên quan camera)
            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSmoothSpeed * Time.fixedDeltaTime
            );

            // Di chuyển bằng MovePosition để không bị vật lý làm xoay lung tung
            Vector3 newPos = rb.position + moveDir * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(newPos);
        }
        else
        {
            // Không di chuyển, để Rigidbody tự xử lý trọng lực
            // (không set velocity để tránh trượt vô ý)
        }
    }

    // =========================================================
    // XOAY CAMERA BẰNG CHUỘT
    // =========================================================
    private void HandleCameraRotation()
    {
        if (cameraPivot == null) return;

        yaw   += lookInput.x * mouseSensitivity;
        pitch -= lookInput.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);

        // Camera chỉ xoay theo chuột, KHÔNG phụ thuộc hướng nhân vật
        cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
