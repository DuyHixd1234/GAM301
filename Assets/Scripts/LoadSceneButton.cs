using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneButton : MonoBehaviour
{
    [Header("Scene cần load")]
    public string sceneName = "Game";

    // Hàm này sẽ được gọi khi bấm Button
    public void LoadScene()
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("LoadSceneButton: Chưa nhập tên scene!");
        }
    }
}
