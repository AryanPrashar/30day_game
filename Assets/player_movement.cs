using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {

        Vector3 velocity = new Vector3(moveInput.x, rb.velocity.y, moveInput.y) * moveSpeed;
        velocity.y = rb.velocity.y;
        rb.velocity = velocity;

        
        Vector3 flatVel = new Vector3(moveInput.x, 0, moveInput.y);
        if (flatVel.sqrMagnitude > 0.001f)
            transform.forward = flatVel;
    }

    
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        Debug.Log("Move Input:" + moveInput);
    }
}