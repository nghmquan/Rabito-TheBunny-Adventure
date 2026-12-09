using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoving : MonoBehaviour
{
    [SerializeField] private Player player;

    [Header("Player move setting")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private bool isMove;

    private float acceleration = 40f;
    private float deceleration = 20f;
    private float inputMove;
    private float moveInput;

    private void Start()
    {
        if(player == null)
        {
            player = GetComponentInParent<Player>();
        }
    }

    private void Update()
    {
        if (IsGamePaused())
        {
            return;
        }

        CheckPlayerMove();
    }

    private void FixedUpdate()
    {
        if (IsGamePaused())
        {
            return;
        }

        Move();
    }

    private void OnDisable()
    {
        ResetInput();
    }

    public void ResetInput()
    {
        moveInput = 0f;
        inputMove = 0f;
        isMove = false;
    }

    private bool IsGamePaused()
    {
        return GameManager.Instance != null && GameManager.Instance.IsPaused;
    }

    // Assign to the Move event of Player Input in the Inspector
    public void OnMove(InputAction.CallbackContext _context)
    {
        if (IsGamePaused())
        {
            return;
        }

        SetMoveInput(_context.ReadValue<Vector2>().x);
    }

    public void SetMoveInput(float _moveX)
    {
        if (IsGamePaused())
        {
            return;
        }

        moveInput = Mathf.Clamp(_moveX, -1f, 1f);
    }

    private float GetInputDirection()
    {
        return moveInput;
    }

    private void CheckPlayerMove()
    {
        if (IsGamePaused())
        {
            return;
        }

        inputMove = GetInputDirection();
        isMove = inputMove != 0f;

        if(inputMove < 0f)
        {
            player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }else if(inputMove > 0f)
        {
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }

    private void Move()
    {
        Vector2 target = new Vector2(inputMove * speed, player.Body.linearVelocity.y);

        float rate = isMove ? acceleration : deceleration;

        player.Body.linearVelocity = Vector2.MoveTowards(player.Body.linearVelocity, target, rate * Time.fixedDeltaTime);
    }

    public bool IsMove
    {
        get { return isMove;}
        set { isMove = value;}
    }
}
