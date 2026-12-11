using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    private float zoom;
    private float zoomMultiplier = 4f;
    [SerializeField] private float minZoom = 2f;
    [SerializeField] private float maxZoom = 7.15f;
    [SerializeField] private float speed = 0f;
    [SerializeField] private float smoothTime = 0.25f;

    [SerializeField] private CinemachineCamera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        zoom = cam.Lens.OrthographicSize;
    }

    // Update is called once per frame
    void Update()
    {
        float scroll = InputSystem.actions.FindAction("Zoom").ReadValue<float>();
        zoom -= scroll * zoomMultiplier;
        zoom = Mathf.Clamp(zoom, minZoom, maxZoom);
        cam.Lens.OrthographicSize = Mathf.SmoothDamp(cam.Lens.OrthographicSize, zoom, ref speed, smoothTime);
    }
}
