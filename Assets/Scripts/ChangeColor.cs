using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ChangeSphereColor()
    {
        gameObject.GetComponent<Renderer>().material.color = Random.ColorHSV();
    }
}
