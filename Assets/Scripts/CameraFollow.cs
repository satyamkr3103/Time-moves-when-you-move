
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public BoxCollider2D bounds;
    float minX, maxX,minY, maxY;
    Vector3 offset;
    Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        offset = transform.position - target.position;

        CalculateBounds();
    }

    void CalculateBounds()
    {
        Bounds b = bounds.bounds;

        float camHalfHeight = cam.orthographicSize;
        float camHalfWidth = camHalfHeight * cam.aspect;

        minX = b.min.x + camHalfWidth;
        maxX = b.max.x - camHalfWidth;
        minY = b.min.y + camHalfHeight;
        maxY = b.max.y - camHalfHeight;
    }
    void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset;

        float clampedX = Mathf.Clamp(desiredPosition.x,minX,maxX);
        float clampedY = Mathf.Clamp(desiredPosition.y,minY,maxY);

        Vector3 clampedPosition = new Vector3(clampedX, clampedY, transform.position.z);

        transform.position = Vector3.Lerp(
            transform.position,
            clampedPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}