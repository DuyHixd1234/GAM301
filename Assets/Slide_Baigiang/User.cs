using UnityEngine;

[System.Serializable]
public class User
{
    public int userId;
    public string username;
    public string email;
    public string token;
    public Role role;
    public Region region;

    public User() { }

    public User(int id, string name, string mail, string t, Role r, Region reg)
    {
        userId = id;
        username = name;
        email = mail;
        token = t;
        role = r;
        region = reg;
    }
}
