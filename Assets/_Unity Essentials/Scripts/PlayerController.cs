using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Moves forward/backward and rotates with WASD/Arrow keys.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Tooltip("Forward/back speed (units/sec).")]
    public float speed = 5.0f;

    [Tooltip("Turn speed (degrees/sec).")]
    public float rotationSpeed = 120.0f;

    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogWarning("PlayerController needs a Rigidbody.");
        }
    }

    private void FixedUpdate()
    {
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

        // Move in the direction the player is facing
        Vector3 movement =
            transform.forward * moveInput.y * speed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);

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
    }
}
