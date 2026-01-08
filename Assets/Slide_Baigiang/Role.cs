using UnityEngine;

[System.Serializable]
public class Role
{
    public int roleId;
    public string roleName;

    public Role(int id, string name)
    {
        roleId = id;
        roleName = name;
    }
}
