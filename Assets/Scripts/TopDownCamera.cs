using UnityEngine;

public class TopDownCamera : MonoBehaviour
{

    [SerializeField] Transform target;
    [SerializeField] Vector3 baseOffset = new Vector3(0f, 14f, -9f);
    [SerializeField] float smoothTime = 0.2f;
    [SerializeField] float zoomSmoothTime = 0.5f;

    float zoom = 1f, zoomVel;
    Vector3 posVel;

  
    public float TargetZoom { get; set; } = 1f;

    void LateUpdate()
    {
        zoom = Mathf.SmoothDamp(zoom, TargetZoom, ref zoomVel, zoomSmoothTime);
        Vector3 desired = target.position + baseOffset * zoom;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref posVel, smoothTime);
        transform.LookAt(target.position);
    }
}

