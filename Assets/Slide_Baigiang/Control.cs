using UnityEngine;

public class Control : MonoBehaviour
{
    public static Control Instance;

    public User currentUser;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetUser(User u)
    {
        currentUser = u;
        Debug.Log("Đã lưu thông tin user: " + u.username);
    }

    public string GetToken()
    {
        if (currentUser == null)
            return null;

        return currentUser.token;
    }
}
