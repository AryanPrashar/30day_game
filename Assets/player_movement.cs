using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class player_movement : MonoBehaviour
{
    private Rigidbody rb;
    public float movementSpeed;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Vector3 velocity = new Vector3(moveInput.x, 0, moveInput.y) * movementSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;

        Vector3 flat_velocity = new Vector3(moveInput.x, 0, moveInput.y);
        if (flat_velocity.sqrMagnitude > 0.001f)
            transform.forward = flat_velocity;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
}
