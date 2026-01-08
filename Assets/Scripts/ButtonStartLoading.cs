using UnityEngine;

public class ButtonStartLoading : MonoBehaviour
{
    public LoadingSlider loadingSlider;

    public void OnClickStart()
    {
        Debug.Log("[ButtonStartLoading] Button CLICKED");

        if (loadingSlider == null)
        {
            Debug.LogError("[ButtonStartLoading] ERROR: loadingSlider reference = NULL");
            return;
        }

        Debug.Log("[ButtonStartLoading] Calling loadingSlider.RestartLoading()");
        loadingSlider.RestartLoading();
    }
}
