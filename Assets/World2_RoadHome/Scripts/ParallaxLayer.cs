using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    public float parallax = 0.8f;

    Transform cam;
    float startX;
    float startCamX;

    void Start()
    {
        cam = Camera.main.transform;
        startX = transform.position.x;
        startCamX = cam.position.x;
    }

    void LateUpdate()
    {
        float dx = cam.position.x - startCamX;
        transform.position = new Vector3(startX + dx * parallax, transform.position.y, transform.position.z);
    }
}