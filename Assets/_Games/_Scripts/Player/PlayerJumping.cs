using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJumping : MonoBehaviour
{
    [SerializeField] private Player player;

    [Header("Player jump setting")]
    [SerializeField] private bool isGround;
    [SerializeField] private bool isJump;
    [SerializeField] private float jumpPower = 0.01f;
    [SerializeField] private float jumpTime = 0.4f;
    [SerializeField] private float jumpMultiplier = 5f;
    [SerializeField] private float fallMultiplier = 1f;
    [SerializeField] private GameObject groundCheck;
    [SerializeField] private LayerMask groundLayer;

    private CapsuleCollider2D capsuleCollider;
    private float jumpCounter;
    private Vector2 vecGravity;

    private bool jumpPressed;
    private bool jumpReleased;

    void Start()
    {
        if(player == null)
        {
            player = GetComponentInParent<Player>();
        }

        if(capsuleCollider == null)
        {
            capsuleCollider = GetComponentInChildren<CapsuleCollider2D>();
        }

        vecGravity = new Vector2(0, -Physics2D.gravity.y);
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsPaused)
        {
            ResetInput();
            return;
        }

        Jump();

        ResetInput();
    }

    private void OnDisable()
    {
        ResetInput();
        isJump = false;        
    }

    public void ResetInput()
    {
        jumpPressed = false;
        jumpReleased = false;
    }

    public void OnJump(InputAction.CallbackContext _context)
    {
        if (_context.performed)
        {
            SetJumpInput(true);
        }
        else if (_context.canceled)
        {
            SetJumpInput(false);
        }
    }

    public void SetJumpInput(bool _pressed)
    {
        if (_pressed)
        {
            jumpPressed = true;
        }
        else
        {
            jumpReleased = true;
        }
    }

    private void Jump()
    {
        if(jumpPressed && IsGrounded())
        {
            player.Body.linearVelocity = new Vector2(player.Body.linearVelocity.x, jumpPower);
            isJump = true;
            jumpMultiplier = 0;
        }

        if(player.Body.linearVelocity.y > 0 && isJump)
        {
            jumpCounter += Time.deltaTime;
            if(jumpCounter > jumpTime)
            {
                isJump = false;
            }

            float t = jumpCounter / jumpTime;
            float currentJump = jumpMultiplier;

            if(t > 0.5f)
            {
                currentJump = jumpMultiplier * (1 - t);
            }

            player.Body.linearVelocity += vecGravity * currentJump * Time.deltaTime;
        }

        if (jumpReleased)
        {
            isJump = false;
            jumpCounter = 0;

            if(player.Body.linearVelocity.y > 0)
            {
                player.Body.linearVelocity = new Vector2(player.Body.linearVelocity.x, player.Body.linearVelocity.y * 0.6f);
            }
        }

        if(player.Body.linearVelocity.y < 0)
        {
            player.Body.linearVelocity -= vecGravity * fallMultiplier * Time.deltaTime;
        }
    }

    public bool IsGrounded()
    {
        isGround = Physics2D.OverlapCapsule(groundCheck.transform.position, 
        new Vector2(capsuleCollider.size.x, capsuleCollider.size.y), CapsuleDirection2D.Horizontal, 0, groundLayer);
        return isGround;
    }
}
