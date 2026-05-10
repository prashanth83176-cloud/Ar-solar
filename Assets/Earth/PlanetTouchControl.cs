using UnityEngine;

public class PlanetTouchControl : MonoBehaviour
{
    // --- Zoom Settings ---
    public float minScale = 0.5f;
    public float maxScale = 5f;
    public float zoomSpeed = 0.1f;

    // --- Rotation Settings ---
    public float rotationSpeed = 0.2f;

    private float initialDistance;
    private Vector3 initialScale;
    private Vector2 previousTouchPosition;
    private bool isRotating = false;

    void Update()
    {
        // --- Handle Pinch Zoom ---
        if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            if (touch1.phase == TouchPhase.Began || touch2.phase == TouchPhase.Began)
            {
                initialDistance = Vector2.Distance(touch1.position, touch2.position);
                initialScale = transform.localScale;
            }
            else
            {
                float currentDistance = Vector2.Distance(touch1.position, touch2.position);
                if (Mathf.Approximately(initialDistance, 0))
                    return;

                float scaleFactor = currentDistance / initialDistance;
                Vector3 newScale = initialScale * scaleFactor;

                // Clamp and smooth zoom
                newScale = Vector3.Max(Vector3.one * minScale, Vector3.Min(Vector3.one * maxScale, newScale));
                transform.localScale = Vector3.Lerp(transform.localScale, newScale, Time.deltaTime * 10f);
            }
        }

        // --- Handle One-Finger Rotation ---
        else if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                previousTouchPosition = touch.position;
                isRotating = true;
            }
            else if (touch.phase == TouchPhase.Moved && isRotating)
            {
                Vector2 delta = touch.deltaPosition;
                float rotationX = -delta.y * rotationSpeed;
                float rotationY = delta.x * rotationSpeed;

                // Rotate around X and Y axes
                transform.Rotate(Vector3.up, rotationY, Space.World);
                transform.Rotate(Vector3.right, rotationX, Space.World);
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                isRotating = false;
            }
        }
    }
}
