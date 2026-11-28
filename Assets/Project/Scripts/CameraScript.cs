using UnityEngine;

public class CameraScript : MonoBehaviour
{

    public GameObject P1, P2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        float avgX = (P1.transform.position.x + P2.transform.position.x)/2;
        Vector3 cameraPos = new(avgX, transform.position.y, transform.position.z);
        transform.position = cameraPos;

    }
}
