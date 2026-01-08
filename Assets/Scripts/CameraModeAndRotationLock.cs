using UnityEngine;

public class PlayerCameraRotationSync : MonoBehaviour
{
    [Header("Camera References")]
    public GameObject camTPS;      // Cam03
    public GameObject camFPS;      // Cam01
    public Transform cameraSource; // MainCamera.transform

    [Header("Rotation Settings")]
    public float fpsTurnSpeed = 150f;
    public float moveSpeed = 5f;

    [Header("Animator")]
    public Animator animator;

    private bool isFPS = false;
    private bool isShooting = false;

    private CharacterController controller;

    private void Start()
    {
        if (cameraSource == null)
            cameraSource = Camera.main.transform;

        controller = GetComponent<CharacterController>();

        camTPS.SetActive(true);
        camFPS.SetActive(false);
    }

    private void Update()
    {
        HandleInput();

        // FPS mode → xoay bằng chuột
        if (isFPS)
        {
            HandleFPSYaw();
            HandleFPSMovement();
        }
        // TPS mode → không ép xoay, chỉ xoay khi đang bắn
        else if (isShooting)
        {
            RotateToCameraYaw();
        }
    }

    // =========================================================
    // INPUT
    // =========================================================
    private void HandleInput()
    {
        // ----- CHUỘT PHẢI: BẬT FPS -----
        if (Input.GetMouseButtonDown(1))
        {
            isFPS = true;

            // sync hướng
            RotateToCameraYaw();

            camTPS.SetActive(false);
            camFPS.SetActive(true);

            if (animator != null)
                animator.enabled = false;
        }

        // ----- THẢ PHẢI: TẮT FPS -----
        if (Input.GetMouseButtonUp(1))
        {
            isFPS = false;

            camFPS.SetActive(false);
            camTPS.SetActive(true);

            if (!isShooting && animator != null)
                animator.enabled = true;
        }

        // ----- CHUỘT TRÁI: BẮT ĐẦU BẮN -----
        if (Input.GetMouseButtonDown(0))
        {
            isShooting = true;
        }

        // ----- NGỪNG BẮN -----
        if (Input.GetMouseButtonUp(0))
        {
            isShooting = false;

            // trả lại rotation tự do trong TPS
            if (!isFPS)
            {
                if (animator != null)
                    animator.enabled = true;
            }
        }
    }

    // =========================================================
    // FPS ROTATION (xoay Y theo chuột)
    // =========================================================
    private void HandleFPSYaw()
    {
        float mouseX = Input.GetAxis("Mouse X") * fpsTurnSpeed * Time.deltaTime;

        if (Mathf.Abs(mouseX) > 0.001f)
            transform.Rotate(0f, mouseX, 0f);
    }

    // =========================================================
    // LOOK AT CAMERA (TPS khi đang bắn, FPS luôn)
    // =========================================================
    private void RotateToCameraYaw()
    {
        Vector3 fwd = cameraSource.forward;
        fwd.y = 0f;

        if (fwd.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(fwd);
    }

    // =========================================================
    // FPS MOVEMENT — không xoay theo hướng chạy
    // =========================================================
    private void HandleFPSMovement()
    {
        // ❗ Chỉ cho phép tiến lên (W)
        float v = Input.GetKey(KeyCode.W) ? 1f : 0f;

        Vector3 camF = cameraSource.forward;
        camF.y = 0;
        camF.Normalize();

        Vector3 move = camF * v;

        if (controller != null)
            controller.Move(move * moveSpeed * Time.deltaTime);
        else
            transform.position += move * moveSpeed * Time.deltaTime;

        // Không xoay theo hướng movement trong FPS
    }


}
