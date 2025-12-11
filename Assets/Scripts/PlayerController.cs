using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float jumpForce = 5f;
    public Animator animator;
    public Rigidbody rb;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float checkRadius = 0.2f;
    public float gravityMultiplier = 2f;

    private bool isGrounded;
    private bool jumpPressed;
    private Vector3 inputDirection;

    void Update()
    {
        // Get movement input (horizontal & vertical for full 3D movement)
        float h = 0f;
        float v = 0f;

        if (Keyboard.current.aKey.isPressed) h = -1f;
        if (Keyboard.current.dKey.isPressed) h = 1f;
        if (Keyboard.current.wKey.isPressed) v = 1f;
        if (Keyboard.current.sKey.isPressed) v = -1f;

        // Normalized movement direction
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

        // Apply directional movement
        Vector3 targetVelocity = new Vector3(inputDirection.x * moveSpeed, rb.velocity.y, inputDirection.z * moveSpeed);
        Vector3 velocityChange = targetVelocity - rb.velocity;

        rb.AddForce(velocityChange, ForceMode.VelocityChange);

        // Extra gravity
        if (!isGrounded && rb.velocity.y < 0)
        {
            rb.velocity += Vector3.up * Physics.gravity.y * gravityMultiplier * Time.fixedDeltaTime;
        }

        // JUMP
        if (jumpPressed && isGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            animator.SetBool("IsJumping", true);
        }

        jumpPressed = false; // reset every frame
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
    }
}
