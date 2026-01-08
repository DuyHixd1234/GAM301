using UnityEngine;
using Unity.Cinemachine;

public class CinemachineZoomController : MonoBehaviour
{
    [Header("Zoom Settings")]
    public float zoomSpeed = 20f;
    public float maxZoom = 100f;

    [Header("Damping Settings")]
    public Vector3 dampingNormal = new Vector3(0.1f, 0.25f, 0.3f);   // lúc chưa zoom
    public Vector3 dampingZoomed = new Vector3(0.6f, 0.6f, 0.6f);   // zoom xa → xoay chậm

    private Cinemachine3rdPersonFollow follow;

    private float baseZoom = 5.98f;
    private float currentZoom;

    void Awake()
    {
        follow = GetComponent<Cinemachine3rdPersonFollow>();
        if (follow == null)
        {
            Debug.LogError("Không tìm thấy Cinemachine3rdPersonFollow!");
        }
    }

    void OnEnable()
    {
        if (follow == null) return;

        currentZoom = baseZoom;

        Vector3 off = follow.ShoulderOffset;
        off.z = currentZoom;
        follow.ShoulderOffset = off;

        follow.Damping = dampingNormal;
    }

    void Update()
    {
        if (follow == null) return;

        // Nếu đang giữ chuột phải
        if (Input.GetMouseButton(1))
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");

            if (Mathf.Abs(scroll) > 0.001f)
            {
                currentZoom += scroll * zoomSpeed;
                currentZoom = Mathf.Clamp(currentZoom, baseZoom, maxZoom);

                Vector3 off = follow.ShoulderOffset;
                off.z = currentZoom;
                follow.ShoulderOffset = off;

                ApplyDamping();
            }
        }
        else
        {
            // Thả chuột phải → reset về offset gốc
            currentZoom = baseZoom;

            Vector3 off = follow.ShoulderOffset;
            off.z = currentZoom;
            follow.ShoulderOffset = off;

            follow.Damping = dampingNormal;
        }
    }

    void ApplyDamping()
    {
        float t = Mathf.InverseLerp(baseZoom, maxZoom, currentZoom);
        follow.Damping = Vector3.Lerp(dampingNormal, dampingZoomed, t);
    }
}
