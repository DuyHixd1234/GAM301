using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class LeaderboardPanelUI : MonoBehaviour
{
    [Header("==== SERVER URL ====")]
    // ⭐ CẬP NHẬT URL AZURE TẠI ĐÂY
    private string baseUrl = "https://lab8gam106-g7f2crc9h8g9ebgp.southeastasia-01.azurewebsites.net/api";
    public string getUsersUrl => baseUrl + "/User";

    [Header("==== LEADERBOARD UI ====")]
    public Transform leaderboardContent;
    public GameObject leaderboardItemPrefab;
    public TextMeshProUGUI statusText;

    private readonly List<GameObject> spawnedItems = new List<GameObject>();

    // ================== DATA CLASS KHỚP JSON BACKEND ==================

    [System.Serializable]
    private class UserList
    {
        public UserItem[] items;
    }

    [System.Serializable]
    private class UserItem
    {
        public int userId;
        public string username;
        public string email;

        // Backend trả:
        //   "region": "Vietnam"
        //   "role": "Admin"
        public string region;
        public string role;
    }

    // ================== EVENT ==================

    private void OnEnable()
    {
        StartCoroutine(LoadLeaderboardCoroutine());
    }

    public void RefreshLeaderboard()
    {
        StartCoroutine(LoadLeaderboardCoroutine());
    }

    // ================== MAIN COROUTINE ==================

    private IEnumerator LoadLeaderboardCoroutine()
    {
        if (statusText != null)
        {
            statusText.text = "Đang tải dữ liệu...";
            statusText.color = Color.white;
        }

        UnityWebRequest req = UnityWebRequest.Get(getUsersUrl);
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
        if (req.result != UnityWebRequest.Result.Success)
#else
        if (req.isHttpError || req.isNetworkError)
#endif
        {
            Debug.LogError("Lỗi load user list: " + req.error);

            if (statusText != null)
            {
                statusText.text = "Không tải được dữ liệu!";
                statusText.color = Color.red;
            }

            yield break;
        }

        string json = req.downloadHandler.text;
        Debug.Log("Resp User List (LeaderboardPanelUI): " + json);

        // Backend trả mảng → phải wrap lại
        string wrappedJson = "{\"items\":" + json + "}";

        UserList list = null;

        try
        {
            list = JsonUtility.FromJson<UserList>(wrappedJson);
        }
        catch (System.Exception ex)
        {
            Debug.LogError("JSON parse error: " + ex.Message);

            if (statusText != null)
            {
                statusText.text = "Lỗi đọc dữ liệu!";
                statusText.color = Color.red;
            }

            yield break;
        }

        ClearOldItems();

        if (list == null || list.items == null || list.items.Length == 0)
        {
            if (statusText != null)
            {
                statusText.text = "Không có người chơi nào.";
                statusText.color = Color.yellow;
            }

            yield break;
        }

        if (statusText != null)
            statusText.text = "";

        // Tạo UI item
        foreach (var u in list.items)
        {
            GameObject row = Instantiate(leaderboardItemPrefab, leaderboardContent);
            spawnedItems.Add(row);

            row.transform.Find("Username Text").GetComponent<TextMeshProUGUI>().text = u.username;
            row.transform.Find("Email Text").GetComponent<TextMeshProUGUI>().text = u.email;

            // Backend trả string → dùng trực tiếp
            row.transform.Find("Region Text").GetComponent<TextMeshProUGUI>().text = u.region;
            row.transform.Find("Role Text").GetComponent<TextMeshProUGUI>().text = u.role;
        }
    }

    // ================== CLEAR ==================

    private void ClearOldItems()
    {
        foreach (var go in spawnedItems)
        {
            if (go != null)
                Destroy(go);
        }
        spawnedItems.Clear();

        for (int i = leaderboardContent.childCount - 1; i >= 0; i--)
        {
            Destroy(leaderboardContent.GetChild(i).gameObject);
        }
    }
}
