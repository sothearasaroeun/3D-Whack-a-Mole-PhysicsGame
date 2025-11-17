using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public float sensitivity = 0.2f; // adjust for feel
    public Transform playerBody;

    private Vector3 lastMousePos;

    void Start()
    {
        // Initialize last mouse position
        lastMousePos = Input.mousePosition;
    }

    void Update()
    {
        // Calculate mouse delta manually
        Vector3 mouseDelta = Input.mousePosition - lastMousePos;
        lastMousePos = Input.mousePosition;

        // Only horizontal rotation
        float mouseX = mouseDelta.x * sensitivity;
        playerBody.Rotate(Vector3.up * mouseX);

        // Left click shooting works normally
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Shoot!");
            // Put your shooting code here
        }

        // Cursor stays visible and free
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
