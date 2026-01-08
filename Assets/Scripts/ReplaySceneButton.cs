using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class ReplaySceneButton : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("Tên scene game cần reload")]
    public string gameSceneName = "GameScene";

    [Tooltip("Tên scene terrain dùng làm bước reset tạm")]
    public string terrainSceneName = "Terrain";

    [Header("Button Reference")]
    public Button replayButton;

    private void Start()
    {
        if (replayButton != null)
        {
            replayButton.onClick.RemoveAllListeners();
            replayButton.onClick.AddListener(() => StartCoroutine(ReplayRoutine()));
        }
    }

    private IEnumerator ReplayRoutine()
    {
        // Bước 1: thử reload scene game
        AsyncOperation reloadOp = SceneManager.LoadSceneAsync(gameSceneName, LoadSceneMode.Single);

        // Chờ load xong
        yield return reloadOp;

        // Kiểm tra nếu reload không reset (cách đơn giản: check static managers)
        // Nếu bạn có GameManager static, có thể reset flag tại đây.
        // Ở đây ta dùng phương án fallback bắt buộc luôn reset lại sạch.

        yield return new WaitForSeconds(0.01f);

        // Bước 2: Load Terrain để reset toàn bộ memory / static
        AsyncOperation terrainOp = SceneManager.LoadSceneAsync(terrainSceneName, LoadSceneMode.Single);
        yield return terrainOp;

        // Chờ 0.01s để hệ thống flush các object
        yield return new WaitForSeconds(0.01f);

        // Bước 3: Load lại GameScene sạch hoàn toàn
        AsyncOperation finalLoadOp = SceneManager.LoadSceneAsync(gameSceneName, LoadSceneMode.Single);
        yield return finalLoadOp;
    }
}
