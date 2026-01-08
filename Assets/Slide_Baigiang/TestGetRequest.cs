using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class TestGetRequest : MonoBehaviour
{
    // URL API ?? l?y name nhân v?t
    // Ví d? backend c?a th?y: GET http://localhost:5000/api/player/getname/1
    [Header("API URL")]
    public string url = "http://localhost:5000/api/player/getname/1";

    private void Start()
    {
        Debug.Log("B?t ??u g?i API GET ?? l?y tên nhân v?t...");
        StartCoroutine(GetRequest(url));
    }

    // =========================
    //  HÀM GET CHU?N ??I C?
    // =========================
    IEnumerator GetRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            // G?i request
            yield return webRequest.SendWebRequest();

            // Ki?m tra l?i
            if (webRequest.result == UnityWebRequest.Result.ConnectionError ||
                webRequest.result == UnityWebRequest.Result.DataProcessingError ||
                webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("L?i GET: " + webRequest.error);
                yield break;
            }

            // L?y JSON tr? v? (name nhân v?t)
            string json = webRequest.downloadHandler.text;
            Debug.Log("Raw JSON nh?n ???c: " + json);

            // N?u server ch? tr? text tên nhân v?t (ví d? "DuyHero")
            // thì in th?ng ra
            Debug.Log("Tên nhân v?t là: " + json);
        }
    }
}
