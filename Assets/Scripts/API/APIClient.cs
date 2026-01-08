using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class APIClient : MonoBehaviour
{
    // URL Azure App Service c?a b?n
    private string baseUrl = "https://lab8gam106-g7f2crc9h8g9ebgp.southeastasia-01.azurewebsites.net/api";

    public static APIClient instance;

    private void Awake()
    {
        instance = this;
    }

    // POST ------------------------------------------------------
    public IEnumerator Post(string endpoint, string json, System.Action<string> callback)
    {
        string url = baseUrl + endpoint;

        using (UnityWebRequest req = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            req.uploadHandler = new UploadHandlerRaw(bodyRaw);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");

            // N?u sau này c?n JWT:
            // req.SetRequestHeader("Authorization", "Bearer " + token);

            yield return req.SendWebRequest();

            // X? lý l?i rõ ràng hon
            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("[API POST ERROR] " + req.error);
                callback?.Invoke(null);
            }
            else
            {
                callback?.Invoke(req.downloadHandler.text);
            }
        }
    }

    // GET -------------------------------------------------------
    public IEnumerator Get(string endpoint, System.Action<string> callback)
    {
        string url = baseUrl + endpoint;

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            req.SetRequestHeader("Content-Type", "application/json");

            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("[API GET ERROR] " + req.error);
                callback?.Invoke(null);
            }
            else
            {
                callback?.Invoke(req.downloadHandler.text);
            }
        }
    }
}
