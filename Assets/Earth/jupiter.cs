using UnityEngine;

public class JupiterRotation : MonoBehaviour
{
    // Rotation speed in degrees per second
    public float rotationSpeed = 45f; // Jupiter's rotation is much faster than Earth's

    void Update()
    {
        // Rotate around the Y-axis (upward axis)
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.Self);
    }
}
