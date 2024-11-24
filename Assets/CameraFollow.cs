using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;    // The object the camera will follow (e.g., the bird).
    public float xOffset = 0f;  // Additional horizontal offset for the camera.

    private Vector3 initialOffset; // Initial offset between the camera and the target.

    void Start()
    {
        if (target != null)
        {
            initialOffset = transform.position - target.position;
        }
    }

    void LateUpdate()
    {
        if (target != null)
        {
            // Calculate the new position for the camera, maintaining the initial Z position.
            Vector3 targetPosition = new Vector3(
                target.position.x + initialOffset.x + xOffset,
                transform.position.y,
                transform.position.z // Keep the Z position fixed to avoid unintended movement.
            );

            transform.position = targetPosition;
        }
    }
}
