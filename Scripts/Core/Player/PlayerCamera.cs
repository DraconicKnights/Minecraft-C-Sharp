using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private float sensX = 100;
    [SerializeField] private float sensY = 100;
    [SerializeField] private float sensZ = 100; // New variable for roll sensitivity
    [SerializeField] private Transform playerBody;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0, 1.6f, 0); // Adjust for head height

    private float xRotation = 0f;
    private float yRotation = 0f;
    private float zRotation = 0f; // New variable for roll

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Locks cursor to screen center
        Cursor.visible = false; // Hide cursor
    }

    private void LateUpdate()
    {
        // Keep camera at player's head position
        transform.position = playerBody.position + cameraOffset;

        // Get Mouse Input
        float mouseX = Input.GetAxis("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxis("Mouse Y") * Time.deltaTime * sensY;
        float mouseZ = Input.GetAxis("Mouse ScrollWheel") * Time.deltaTime * sensZ; // New input for roll

        // Rotate the player left/right (Yaw)
        yRotation += mouseX;
        playerBody.rotation = Quaternion.Euler(0, yRotation, 0); // Rotate player based on yaw

        // Rotate the camera up/down (Pitch)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Prevent flipping

        // Rotate the camera roll (Roll)
        zRotation += mouseZ;
        zRotation = Mathf.Clamp(zRotation, -90f, 90f); // Limit roll

        transform.localRotation = Quaternion.Euler(xRotation, 0, zRotation); // Apply pitch and roll to camera
    }
}