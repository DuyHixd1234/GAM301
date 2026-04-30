using UnityEngine;

public class SetActive : MonoBehaviour
{
    [Header("Target Objects")]
    public GameObject[] targets;

    public enum ActiveMode
    {
        SetTrue,
        SetFalse,
        Destroy
    }

    [Header("Mode")]
    public ActiveMode mode;

    public void Apply()
    {
        if (targets == null || targets.Length == 0) return;

        if (mode == ActiveMode.Destroy)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] != null)
                {
                    Destroy(targets[i]);
                    targets[i] = null; // clear reference to avoid accidental reuse
                }
            }
            return;
        }

        bool activeValue = (mode == ActiveMode.SetTrue);

        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != null)
            {
                targets[i].SetActive(activeValue);
            }
        }
    }
}
