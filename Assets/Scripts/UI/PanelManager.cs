using UnityEngine;

public class SwitchPanel : MonoBehaviour
{
    public GameObject offPanel;
    public GameObject onPanel;

    public void Switch()
    {
        offPanel.SetActive(false);
        onPanel.SetActive(true);
    }
}
