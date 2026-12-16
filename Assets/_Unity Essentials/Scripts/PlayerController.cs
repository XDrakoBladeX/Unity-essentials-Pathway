
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5.0f;
    public float rotationSpeed = 120.0f;
    public float jumpForce = 6.0f;

    private Rigidbody rb;
    private Collider playerCollider;
    private bool jumpRequested;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerCollider = GetComponentInChildren<Collider>();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        if (rb == null || Keyboard.current == null)
            return;

        Vector2 moveInput = Vector2.zero;

        // Forward / backward
        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
        {
            moveInput.y = 1f;
        }

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
        {
            moveInput.y = -1f;
        }

        // Left / right
        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            moveInput.x = -1f;
        }

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            moveInput.x = 1f;
        }

        // Movement while preserving vertical velocity
        Vector3 movement =
            transform.forward * moveInput.y * speed;

        rb.linearVelocity = new Vector3(
            movement.x,
            rb.linearVelocity.y,
            movement.z
        );

        // Reverse steering while moving backward
        float turnDirection = moveInput.x;

        if (moveInput.y < 0)
        {
            turnDirection = -turnDirection;
        }

        float turn =
            turnDirection * rotationSpeed * Time.fixedDeltaTime;

        Quaternion turnRotation =
            Quaternion.Euler(0f, turn, 0f);

        rb.MoveRotation(rb.rotation * turnRotation);

        // Jump
        if (jumpRequested && IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce,
                ForceMode.VelocityChange);
        }

        jumpRequested = false;
    }

    private bool IsGrounded()
    {
        if (playerCollider == null)
            return false;

        return Physics.Raycast(
            playerCollider.bounds.center,
            Vector3.down,
            playerCollider.bounds.extents.y + 0.15f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );
    }
}
