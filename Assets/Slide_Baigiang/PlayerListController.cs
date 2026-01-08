using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class PlayerListController : MonoBehaviour
{
    [System.Serializable]
    public class PlayerInfo
    {
        public int playerId;
        public string playerName;
        public int level;
    }

    [System.Serializable]
    public class PlayerListResponse
    {
        public PlayerInfo[] players;
    }

    public string apiUrl = "http://localhost:5000/api/player/list";

    private void Start()
    {
        StartCoroutine(GetPlayers());
    }

    IEnumerator GetPlayers()
    {
        Debug.Log("Đang lấy danh sách Player...");

        UnityWebRequest req = UnityWebRequest.Get(apiUrl);

        // Nếu có token
        if (Control.Instance != null && Control.Instance.currentUser != null)
        {
            req.SetRequestHeader("Authorization", "Bearer " + Control.Instance.currentUser.token);
        }

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Lỗi: " + req.error);
            yield break;
        }

        string json = req.downloadHandler.text;
        Debug.Log("JSON nhận được: " + json);

        PlayerListResponse list = JsonUtility.FromJson<PlayerListResponse>(json);

        Debug.Log("===== DANH SÁCH NGƯỜI CHƠI =====");

        foreach (var p in list.players)
        {
            Debug.Log($"ID: {p.playerId}, Name: {p.playerName}, Level: {p.level}");
        }
    }
}
