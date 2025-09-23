using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Rigidbody2D rb;

    private Vector2 moveInput;
    private PlayerControls controls;

    void OnEnable()
    {
        if (controls == null)
        {
            controls = new PlayerControls();
            controls.Gameplay.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
            controls.Gameplay.Move.canceled += ctx => moveInput = Vector2.zero;
        }

        controls.Gameplay.Enable();
    }

    void OnDisable()
    {
        if (controls != null)
        {
            controls.Gameplay.Disable();
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }
}
