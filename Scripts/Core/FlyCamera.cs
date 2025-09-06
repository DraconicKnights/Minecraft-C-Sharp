using UnityEngine;

public class FlyCamera : MonoBehaviour
{
    public float moveSpeed = 10f; 
    public float boostMultiplier = 3f; 
    public float mouseSensitivity = 2f; 
    public bool invertY = false; 

    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMovement();
        HandleRotation();
        HandleExit();
    }

    void HandleMovement()
    {
        float speed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? boostMultiplier : 1f);

        Vector3 direction = new Vector3(
            Input.GetAxis("Horizontal"), 
            0, 
            Input.GetAxis("Vertical")
        );

        if (Input.GetKey(KeyCode.Space)) direction.y += 1; 
        if (Input.GetKey(KeyCode.LeftControl)) direction.y -= 1; 

        transform.position += transform.TransformDirection(direction) * speed * Time.deltaTime;
    }

    void HandleRotation()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * (invertY ? 1 : -1);

        rotationX += mouseX;
        rotationY = Mathf.Clamp(rotationY + mouseY, -90f, 90f);

        transform.rotation = Quaternion.Euler(rotationY, rotationX, 0f);
    }

    void HandleExit()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
