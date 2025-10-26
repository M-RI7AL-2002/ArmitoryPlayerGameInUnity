using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // The player or object to follow
    public Vector3 offset = new Vector3(0f, 3f, -6f);
    public float smoothSpeed = 0.125f;

    [Header("Mouse Controls")]
    public float mouseSensitivity = 3f;
    public float rotationYMin = -20f;
    public float rotationYMax = 60f;
    public float scrollSensitivity = 2f;
    public float minDistance = 2f;
    public float maxDistance = 10f;

    private float currentYaw = 0f;
    private float currentPitch = 20f;
    private float currentDistance;

    void Start()
    {
        currentDistance = offset.magnitude; // start distance
        Cursor.lockState = CursorLockMode.Locked; // lock cursor to center
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // --- Mouse input ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        currentYaw += mouseX;
        currentPitch -= mouseY;
        currentPitch = Mathf.Clamp(currentPitch, rotationYMin, rotationYMax);

        // --- Scroll for zoom ---
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        currentDistance -= scroll * scrollSensitivity;
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);

        // --- Calculate new camera position ---
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0);
        Vector3 desiredPosition = target.position - rotation * Vector3.forward * currentDistance;

        // Smooth movement
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Always look at the player
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
