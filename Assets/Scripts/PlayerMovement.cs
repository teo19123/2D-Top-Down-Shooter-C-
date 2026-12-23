using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpSpeed = 10f;
    [SerializeField] private float dashSpeed = 16f;
    [SerializeField, Min(0.01f)] private float dashDuration = 0.15f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    private readonly GroundedState grounded = new GroundedState();
    private readonly AirborneState airborne = new AirborneState();
    private readonly DashingState dashing = new DashingState();
    private PlayerState state;
    private Rigidbody2D body;

    private float moveInput;
    private float facingDirection = 1f;
    private float dashDirection;
    private float dashTimeLeft;
    private float savedGravity;
    private bool jumpPressed;
    private bool dashPressed;
    private bool canDash = true;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        state = airborne;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<float>();

        if (moveInput != 0f)
            facingDirection = Mathf.Sign(moveInput);
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
            jumpPressed = true;
    }

    public void OnDash(InputValue value)
    {
        if (value.isPressed)
            dashPressed = true;
    }

    private void FixedUpdate()
    {
        if (state == dashing && dashTimeLeft <= 0f)
            EndDash();

        if (state != dashing)
        {
            state = IsGrounded() ? (PlayerState)grounded : airborne;
            if (state == grounded)
                canDash = true;

            if (dashPressed && canDash)
                StartDash();
        }

        body.linearVelocity = state.GetVelocity(this);
        jumpPressed = false;
        dashPressed = false;
    }

    private bool IsGrounded()
    {
        return groundCheck != null && body.linearVelocity.y <= 0f &&
               Physics2D.OverlapCircle(groundCheck.position, 0.15f, groundLayer) != null;
    }

    private void StartDash()
    {
        state = dashing;
        canDash = false;
        dashDirection = facingDirection;
        dashTimeLeft = dashDuration;
        savedGravity = body.gravityScale;
        body.gravityScale = 0f;
    }

    private void EndDash()
    {
        body.gravityScale = savedGravity;
        state = airborne;
    }

}
