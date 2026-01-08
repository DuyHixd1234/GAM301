using UnityEngine;
using System.Collections.Generic;

public class ActiveSwitcher : MonoBehaviour
{
    [Header("Object A (initially inactive)")]
    public GameObject objectA;

    [Header("Objects B (hidden from start)")]
    public List<GameObject> objectsB = new List<GameObject>();

    private bool hasAActivated = false;  // đánh dấu A đã từng active lần đầu
    private bool switched = false;

    void Start()
    {
        // đảm bảo B tắt sẵn
        foreach (var obj in objectsB)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }

    void Update()
    {
        if (switched) return;

        // Nếu objectA bị null hoặc destroy → check chỉ khi đã từng active trước đó
        if (objectA == null)
        {
            if (hasAActivated)
                ActivateB();
            return;
        }

        // Khi A được bật lần đầu → bắt đầu giám sát
        if (!hasAActivated && objectA.activeInHierarchy)
        {
            hasAActivated = true;
            return;
        }

        // Sau khi đã active 1 lần → nếu nó tắt đi thì bật B
        if (hasAActivated && !objectA.activeInHierarchy)
        {
            ActivateB();
        }
    }

    private void ActivateB()
    {
        switched = true;

        foreach (var obj in objectsB)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }
}
