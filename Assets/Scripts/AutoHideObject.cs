using UnityEngine;

public class AutoHideObject : MonoBehaviour
{
    public float delay = 30f;

    private void Start()
    {
        StartCoroutine(HideRoutine());
    }

    private System.Collections.IEnumerator HideRoutine()
    {
        yield return new WaitForSeconds(delay);

        // ẨN OBJECT CHA HOẶC CHÍNH NÓ
        gameObject.SetActive(false);

        // Không destroy bất cứ thứ gì
        // Không xóa khỏi scene, không xóa prefab
    }
}
