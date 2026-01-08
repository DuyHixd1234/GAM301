using UnityEngine;

public class ForceCursorVisible : MonoBehaviour
{
    void OnEnable()
    {
        // Khi panel bật → ép hiện cursor
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // Ngăn các script khác ẩn chuột
        StartCoroutine(ForceCursorRoutine());
    }

    void OnDisable()
    {
        // Nếu bạn muốn: khi panel tắt → game có thể ẩn chuột lại
        // (tùy bạn, nếu không muốn thì xoá 2 dòng này)
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Luôn giữ cursor visible dù script khác cố ẩn nó
    private System.Collections.IEnumerator ForceCursorRoutine()
    {
        while (gameObject.activeInHierarchy)
        {
            if (!Cursor.visible)
                Cursor.visible = true;

            if (Cursor.lockState != CursorLockMode.None)
                Cursor.lockState = CursorLockMode.None;

            yield return null; // kiểm tra mỗi frame
        }
    }
}
