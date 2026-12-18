using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class ComplexPlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float maxSpeed = 8f;
    public float acceleration = 45f;
    public float deceleration = 65f;
    public float turnMultiplier = 2f;

    [Header("Jump & Weight Settings")]
    public float jumpForce = 7f;
    public float fallGravityMultiplier = 2.5f;
    public float groundCheckDistance = 1.1f; // Adjust based on your character's height
    public LayerMask groundLayer;

    private Rigidbody rb;
    private Vector3 moveDirection;
    private bool jumpRequested;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Prevents the character capsule from tipping over like a bowling pin
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Check if standing on the ground
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);

        moveDirection = Vector3.zero;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            moveDirection += Vector3.forward;

        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            moveDirection += Vector3.back;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            moveDirection += Vector3.left;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            moveDirection += Vector3.right;

        moveDirection = moveDirection.normalized;

        // Only allow jumping when grounded
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            jumpRequested = true;
        }
    }

    void FixedUpdate()
    {
        HandleMovement();
        HandleJumpAndGravity();
    }

    private void HandleMovement()
    {
        // Calculate target speed on X and Z axes only
        Vector3 targetVelocity = moveDirection * maxSpeed;
        Vector3 currentHorizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // Choose acceleration when moving, deceleration when stopping
        float rate = (moveDirection.magnitude > 0.1f) ? acceleration : deceleration;

        // Apply extra grip if changing direction sharply
        if (moveDirection.magnitude > 0.1f && Vector3.Dot(moveDirection, currentHorizontalVelocity.normalized) < 0f)
        {
            rate *= turnMultiplier;
        }

        // Smoothly move current velocity toward target velocity
        Vector3 newHorizontalVelocity = Vector3.MoveTowards(
            currentHorizontalVelocity,
            targetVelocity,
            rate * Time.fixedDeltaTime
        );

        // Apply horizontal velocity while keeping vertical (falling/jumping) velocity intact
        rb.linearVelocity = new Vector3(newHorizontalVelocity.x, rb.linearVelocity.y, newHorizontalVelocity.z);
    }

    private void HandleJumpAndGravity()
    {
        if (jumpRequested)
        {
            // Reset vertical velocity before jumping for consistent jump height
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpRequested = false;
        }

        // Pull the player down faster when falling to eliminate floatiness
        if (rb.linearVelocity.y < 0)
        {
            rb.AddForce(Vector3.up * Physics.gravity.y * (fallGravityMultiplier - 1f), ForceMode.Acceleration);
        }
    }
}
