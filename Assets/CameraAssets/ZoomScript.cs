using UnityEngine;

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
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.0001f)
            zoomSize -= scroll * speed;

        zoomSize = Mathf.Clamp(zoomSize, minZoomSize, maxZoomSize);
        cachedCamera.orthographicSize = zoomSize;
    }
}
