using UnityEngine;
using UnityEngine.InputSystem;

public class ZoomScript : MonoBehaviour
{
    public float speed = 5f;
    public float minZoomSize = 4f;
    public float maxZoomSize = 30f;

    private float zoomSize;
    private Camera cachedCamera;

    private void Awake()
    {
        cachedCamera = GetComponent<Camera>();
        zoomSize = cachedCamera.orthographicSize;
    }

    // Update is called once per frame
    void Update()
    {
        float scroll = Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;
        if (Mathf.Abs(scroll) > 0.0001f)
            zoomSize -= scroll * speed;

        zoomSize = Mathf.Clamp(zoomSize, minZoomSize, maxZoomSize);
        cachedCamera.orthographicSize = zoomSize;
    }
}
