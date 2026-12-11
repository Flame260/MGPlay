using UnityEngine;

public class CameraFit : MonoBehaviour
{
    public float gameWidth = 9f;

    void Awake()
    {
        Camera cam = GetComponent<Camera>();
        cam.orthographicSize = gameWidth / (2f * cam.aspect);
    }
}
