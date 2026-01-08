using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class LoginRegisterUI : MonoBehaviour
{
    [Header("==== PANELS ====")]
    public GameObject loginPanel;
    public GameObject registerPanel;
    public GameObject leaderboardPanel;

    [Header("==== LOGIN INPUT ====")]
    public TMP_InputField loginUsername;
    public TMP_InputField loginPassword;

    [Header("==== REGISTER INPUT ====")]
    public TMP_InputField regUsername;
    public TMP_InputField regPassword;
    public TMP_InputField regEmail;
    public TMP_Dropdown regRegion;

    [Header("==== BUTTONS ====")]
    public Button loginButton;
    public Button goRegisterButton;
    public Button regButton;
    public Button backToLoginButton;

    [Header("==== MESSAGE ====")]
    public TextMeshProUGUI messageText;

    [Header("==== SERVER URL ====")]
    private string baseUrl = "https://lab8gam106-g7f2crc9h8g9ebgp.southeastasia-01.azurewebsites.net/api";

    // Endpoint chuẩn theo backend ASP.NET Core
    public string loginUrl => baseUrl + "/Auth/Login";
    public string registerUrl => baseUrl + "/Auth/Register";
    public string getUsersUrl => baseUrl + "/User";
    public string getRegionsUrl => baseUrl + "/RegionApi";

    [Header("==== LEADERBOARD ====")]
    public Transform leaderboardContent;
    public GameObject leaderboardItemPrefab;

    [Header("==== PLAY PANEL ====")]
    public GameObject playPanel;
    public TextMeshProUGUI playPlayerName;
    public Button logoutButton;

    private string currentUsername = "";

    private List<RegionInfo> loadedRegions = new List<RegionInfo>();

    void Start()
    {
        Debug.Log("=== App Started ===");

        loginButton.onClick.AddListener(OnLoginClicked);
        goRegisterButton.onClick.AddListener(ShowRegisterPanel);
        regButton.onClick.AddListener(OnRegisterClicked);
        backToLoginButton.onClick.AddListener(ShowLoginPanel);
        logoutButton.onClick.AddListener(OnLogoutClicked);

        ShowLoginPanel();

        StartCoroutine(LoadRegions());
    }

    // ================== LOAD REGIONS ======================
    IEnumerator LoadRegions()
    {
        Debug.Log("Đang tải danh sách Region từ server...");

        UnityWebRequest req = UnityWebRequest.Get(getRegionsUrl);
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Lỗi load Region: " + req.error);
            ShowMessage("Không tải được danh sách Region!", Color.red);
            yield break;
        }

        Debug.Log("Dữ liệu Region nhận được: " + req.downloadHandler.text);

        // Backend trả array → Unity yêu cầu wrapper
        string wrapped = "{\"items\":" + req.downloadHandler.text + "}";
        RegionList wrapper = JsonUtility.FromJson<RegionList>(wrapped);

        loadedRegions = wrapper.items.ToList();

        regRegion.ClearOptions();
        regRegion.AddOptions(loadedRegions.Select(r => r.name).ToList());

        Debug.Log("Load Region thành công! Tổng: " + loadedRegions.Count);
    }

    // ================== LOGIN ======================
    void OnLoginClicked()
    {
        Debug.Log("Click Login");
        StartCoroutine(LoginRequest(loginUsername.text, loginPassword.text));
    }

    IEnumerator LoginRequest(string user, string pass)
    {
        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            ShowMessage("Vui lòng nhập Username & Password!", Color.red);
            yield break;
        }

        string json = "{\"Username\":\"" + user + "\",\"Password\":\"" + pass + "\"}";
        Debug.Log("Gửi Login JSON: " + json);

        UnityWebRequest req = new UnityWebRequest(loginUrl, "POST");
        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

        req.uploadHandler = new UploadHandlerRaw(body);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();
        Debug.Log("Resp Login: " + req.downloadHandler.text);

        if (req.result != UnityWebRequest.Result.Success)
        {
            ShowMessage("Lỗi kết nối server!", Color.red);
            yield break;
        }

        string resp = req.downloadHandler.text;

        if (resp.Contains("không tồn tại"))
        {
            ShowMessage("Username không tồn tại → chuyển sang Đăng ký!", Color.yellow);
            yield return new WaitForSeconds(1f);
            ShowRegisterPanel();
            regUsername.text = user;
        }
        else if (resp.Contains("Sai mật khẩu"))
        {
            ShowMessage("Sai mật khẩu!", Color.red);
        }
        else if (resp.Contains("\"isSuccess\":true"))
        {
            currentUsername = user;
            StartCoroutine(GoToPlayPanel());
            ShowMessage("Đăng nhập thành công!", Color.green);

            yield return new WaitForSeconds(1f);
            StartCoroutine(LoadLeaderboard());
        }
        else
        {
            ShowMessage("Lỗi không xác định!", Color.red);
        }
    }

    // ================== REGISTER ======================
    void OnRegisterClicked()
    {
        Debug.Log("Click Register");

        if (regUsername.text == "" || regPassword.text == "" || regEmail.text == "")
        {
            ShowMessage("Vui lòng nhập đầy đủ thông tin!", Color.red);
            return;
        }

        StartCoroutine(RegisterRequest());
    }

    IEnumerator RegisterRequest()
    {
        int regionId = loadedRegions[regRegion.value].regionId;

        string json =
            "{"
            + "\"Username\":\"" + regUsername.text + "\","
            + "\"Password\":\"" + regPassword.text + "\","
            + "\"Email\":\"" + regEmail.text + "\","
            + "\"RegionId\":" + regionId + ","
            + "\"RoleId\":2"
            + "}";

        Debug.Log("Gửi Register JSON: " + json);

        UnityWebRequest req = new UnityWebRequest(registerUrl, "POST");
        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

        req.uploadHandler = new UploadHandlerRaw(body);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        Debug.Log("Resp Register: " + req.downloadHandler.text);

        string resp = req.downloadHandler.text;

        if (resp.Contains("\"isSuccess\":true"))
        {
            ShowMessage("Đăng ký thành công!", Color.green);
            yield return new WaitForSeconds(1f);
            ShowLoginPanel();
        }
        else
        {
            ShowMessage(resp, Color.red);
        }
    }

    // ================== LEADERBOARD ======================
    IEnumerator LoadLeaderboard()
    {
        Debug.Log("Đang load leaderboard...");

        UnityWebRequest req = UnityWebRequest.Get(getUsersUrl);
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            ShowMessage("Không tải được danh sách user!", Color.red);
            yield break;
        }

        Debug.Log("Resp User List: " + req.downloadHandler.text);

        string wrapped = "{\"items\":" + req.downloadHandler.text + "}";
        UserList users = JsonUtility.FromJson<UserList>(wrapped);

        foreach (Transform child in leaderboardContent)
            Destroy(child.gameObject);

        foreach (var u in users.items)
        {
            GameObject item = Instantiate(leaderboardItemPrefab, leaderboardContent);
            item.transform.Find("Username").GetComponent<TextMeshProUGUI>().text = u.username;
            item.transform.Find("Email").GetComponent<TextMeshProUGUI>().text = u.email;
            item.transform.Find("Region").GetComponent<TextMeshProUGUI>().text = u.region;
            item.transform.Find("Role").GetComponent<TextMeshProUGUI>().text = u.role;
        }

        leaderboardPanel.SetActive(true);
        loginPanel.SetActive(false);
        registerPanel.SetActive(false);
    }

    // ================== UI SWITCH ======================
    void ShowLoginPanel()
    {
        loginPanel.SetActive(true);
        registerPanel.SetActive(false);
        leaderboardPanel.SetActive(false);
        playPanel.SetActive(false);
        ClearMessage();
    }

    void ShowRegisterPanel()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(true);
        leaderboardPanel.SetActive(false);
        playPanel.SetActive(false);
        ClearMessage();
    }

    // ================== MESSAGE ======================
    void ShowMessage(string msg, Color color)
    {
        messageText.text = msg;
        messageText.color = color;
    }

    void ClearMessage()
    {
        messageText.text = "";
    }

    // ================== PLAY PANEL / LOGOUT ======================
    IEnumerator GoToPlayPanel()
    {
        yield return new WaitForSeconds(1f);

        loginPanel.SetActive(false);
        registerPanel.SetActive(false);
        leaderboardPanel.SetActive(false);

        playPanel.SetActive(true);
        playPlayerName.text = "Player: " + currentUsername;
    }

    void OnLogoutClicked()
    {
        StartCoroutine(LogoutRoutine());
    }

    IEnumerator LogoutRoutine()
    {
        yield return new WaitForSeconds(0.5f);

        playPanel.SetActive(false);
        loginPanel.SetActive(true);

        ClearMessage();
    }
}

// ============= DATA CLASSES =============

[System.Serializable]
public class UserList
{
    public UserInfo[] items;
}

[System.Serializable]
public class UserInfo
{
    public int userId;
    public string username;
    public string email;
    public string region; // string từ backend
    public string role;   // string từ backend
}

[System.Serializable]
public class RegionList
{
    public RegionInfo[] items;
}

[System.Serializable]
public class RegionInfo
{
    public int regionId;
    public string name;
}
