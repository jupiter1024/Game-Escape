using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // --- Public Variables ---
    public float moveSpeed = 3f;
    public float jumpForce = 5f;
    public Animator animator;
    public Rigidbody rb;

    // Camera Transform for Camera-Relative Movement
    public Transform mainCamera; // <-- NEW: Drag your Main Camera GameObject here in the Inspector

    public Transform groundCheck;
    public LayerMask groundLayer;
    public float checkRadius = 0.2f;
    public float gravityMultiplier = 2f;

    // --- Private Variables ---
    private bool isGrounded;
    private bool jumpPressed;
    private Vector3 inputDirection;

    void Update()
    {
        // Get movement input (horizontal & vertical)
        float h = 0f;
        float v = 0f;

        if (Keyboard.current.aKey.isPressed) h = -1f;
        if (Keyboard.current.dKey.isPressed) h = 1f;
        if (Keyboard.current.wKey.isPressed) v = 1f;
        if (Keyboard.current.sKey.isPressed) v = -1f;

        // Normalized movement direction (local to the keyboard input axes)
        inputDirection = new Vector3(h, 0f, v).normalized;

        // SET ANIMATION VALUES
        animator.SetFloat("Speed", inputDirection.magnitude); // 0 to 1
        animator.SetFloat("Direction", h); // left/right

        // Handle jump input
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpPressed = true;
        }

        // Land -> stop jump animation
        if (isGrounded)
            animator.SetBool("IsJumping", false);
    }

    void FixedUpdate()
    {
        // Ground check
        isGrounded = Physics.CheckSphere(groundCheck.position, checkRadius, groundLayer);

        // --- CAMERA-RELATIVE MOVEMENT LOGIC ---

        // 1. Get the camera's forward and right vectors
        Vector3 forward = mainCamera.forward;
        Vector3 right = mainCamera.right;

        // 2. Ignore the Y component to keep movement strictly horizontal
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        // 3. Use the camera vectors to calculate the world-space direction based on input
        // inputDirection.z (v) is forward/backward
        // inputDirection.x (h) is left/right
        Vector3 desiredMoveDirection = (forward * inputDirection.z) + (right * inputDirection.x);

        // --- Apply Movement and Rotation ---

        // Only apply rotation if the character is receiving input
        if (desiredMoveDirection.magnitude >= 0.1f)
        {
            // Rotate the character to face the direction of movement
            Quaternion targetRotation = Quaternion.LookRotation(desiredMoveDirection);
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, Time.fixedDeltaTime * 10f);
        }

        // Calculate target velocity using the desired direction
        Vector3 targetVelocity = new Vector3(desiredMoveDirection.x * moveSpeed, rb.velocity.y, desiredMoveDirection.z * moveSpeed);
        Vector3 velocityChange = targetVelocity - rb.velocity;

        // Apply directional movement
        rb.AddForce(velocityChange, ForceMode.VelocityChange);

        // Extra gravity for better jump feel
        if (!isGrounded && rb.velocity.y < 0)
        {
            rb.velocity += Vector3.up * Physics.gravity.y * gravityMultiplier * Time.fixedDeltaTime;
        }

        // JUMP
        if (jumpPressed && isGrounded)
        {
            // Reset vertical velocity before adding jump force
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            animator.SetBool("IsJumping", true);
        }

        jumpPressed = false; // reset every frame
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
    }
}