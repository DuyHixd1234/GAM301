using UnityEngine;

[System.Serializable]
public class Region
{
    public int regionId;
    public string regionName;
    public string serverUrl;

    public Region(int id, string name, string url)
    {
        regionId = id;
        regionName = name;
        serverUrl = url;
    }
}
