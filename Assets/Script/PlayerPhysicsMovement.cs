using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField] private float moveSpeed = 5f;    // Movement speed
    [SerializeField] private float jumpForce = 5f;     // Jump strength
    [SerializeField] private float groundCheckDistance = 1.1f; // Distance to check if grounded

    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // Prevent tipping over
    }

    void Update()
    {
        // Check if grounded using raycast
        isGrounded = IsGrounded();

        // Jumping mechanic: Space key only works when grounded
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        // Player movement inputs for WASD or Arrow keys
        float moveX = 0f;
        float moveZ = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) moveZ += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) moveZ -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moveX += 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moveX -= 1f;

        // Move in direction of input
        Vector3 moveDir = new Vector3(moveX, 0f, moveZ).normalized;

        // Apply movement with the current Y velocity (to preserve jumping/gravity)
        Vector3 targetVelocity = moveDir * moveSpeed;
        rb.velocity = new Vector3(targetVelocity.x, rb.velocity.y, targetVelocity.z);
    }

    // Method for jumping
    private void Jump()
    {
        // Apply jump force directly on Y axis
        rb.velocity = new Vector3(rb.velocity.x, jumpForce, rb.velocity.z);
    }

    // Check if the player is grounded using a raycast
    bool IsGrounded()
    {
        // Simple raycast down to check if the player is touching the ground
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
    }
}
