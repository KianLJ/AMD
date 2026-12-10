using UnityEngine;

public class DriveWheel : MonoBehaviour
{
    public void AddAcceleration(Rigidbody rb, Vector3 direction, float acceleration, float speed)
    {
        rb.AddForceAtPosition(direction * (acceleration * speed), transform.position, ForceMode.Acceleration);
    }
}
