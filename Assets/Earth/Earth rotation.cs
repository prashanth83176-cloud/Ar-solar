using UnityEngine;

public class EarthRotation : MonoBehaviour
{
    // Rotation speed in degrees per second
    public float rotationSpeed = 15f;

    void Update()
    {
        // Rotate around the Y-axis
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.Self);
    }
}
