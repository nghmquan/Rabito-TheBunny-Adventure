using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerControl : Singleton<PlayerControl>
{
    [SerializeField] private Player playerPrefab;
    [SerializeField] private float deathCooldown = 0.5f; // Tránh mất mạng liên tục

    private PlayerInput playerInput;
    private Player player;
    private PlayerMoving moving;
    private PlayerJumping jumping;
    private Vector3 respawnPosition;
    private Vector2 savedVelocity;
    private float lastDeathTime;
    private float keyboardMoveInput;
    private bool mobileLeftPressed;
    private bool mobileRightPressed;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        playerInput = GetComponent<PlayerInput>();
    }

    private void Start()
    {
        if (Instance != this)
        {
            return;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPauseChanged += HandlePauseChanged;
        }
    }

    protected override void OnDestroy()
    {
        if (Instance == this && GameManager.Instance != null)
        {
            GameManager.Instance.OnPauseChanged -= HandlePauseChanged;
        }

        base.OnDestroy();
    }

    private void HandlePauseChanged(bool _isPaused)
    {
        if (player == null)
        {
            return;
        }

        if (_isPaused)
        {
            keyboardMoveInput = 0f;
            mobileLeftPressed = false;
            mobileRightPressed = false;

            if (playerInput != null)
            {
                playerInput.DeactivateInput();
            }

            if (moving != null)
            {
                moving.ResetInput();
            }

            if (jumping != null)
            {
                jumping.ResetInput();
            }

            if (player.Body != null)
            {
                savedVelocity = player.Body.linearVelocity;
                player.Body.linearVelocity = Vector2.zero;
                player.Body.simulated = false;
            }

            if (player.Animate != null)
            {
                player.Animate.speed = 0f;
            }
        }
        else
        {
            if (player.Body != null)
            {
                player.Body.simulated = true;
                player.Body.linearVelocity = savedVelocity;
            }

            if (player.Animate != null)
            {
                player.Animate.speed = 1f;
            }

            if (playerInput != null && GameManager.Instance != null && GameManager.Instance.IsGameplayState())
            {
                playerInput.ActivateInput();
            }
        }
    }

    public void CleanupLevelPlayer()
    {
        if (playerInput != null)
        {
            playerInput.DeactivateInput();
        }

        savedVelocity = Vector2.zero;
        keyboardMoveInput = 0f;
        mobileLeftPressed = false;
        mobileRightPressed = false;
        player = null;
        moving = null;
        jumping = null;
        lastDeathTime = float.NegativeInfinity;
    }

    public void InitializeLevelPlayer()
    {
        CleanupLevelPlayer();

        StartPoint startPoint = StartPoint.Current;
        if (startPoint == null)
        {
            Debug.LogError("Level chưa có Start Point.");
            return;
        }

        respawnPosition = startPoint.transform.position;
        player = Instantiate(playerPrefab, respawnPosition, Quaternion.identity);
        moving = player.GetComponentInChildren<PlayerMoving>();
        jumping = player.GetComponentInChildren<PlayerJumping>();

        if (CameraManager.Instance != null)
        {
            CameraManager.Instance.SetTarget(player);
        }

        if (playerInput != null)
        {
            playerInput.ActivateInput();
        }
    }

    public void SetCheckpoint(Vector3 _postion)
    {
        respawnPosition = _postion;
    }

    [ContextMenu("Test mất mạng")]
    public void KillPlayer()
    {
        if (player == null || (GameManager.Instance != null && GameManager.Instance.IsPaused) || Time.time - lastDeathTime < deathCooldown)
        {
            return;
        }

        lastDeathTime = Time.time;

        if (GameManager.Instance.LoseLife())
        {
            Respawn();
        }
    }

    public void Respawn()
    {
        savedVelocity = Vector2.zero;
        keyboardMoveInput = 0f;
        mobileLeftPressed = false;
        mobileRightPressed = false;

        if (moving != null)
        {
            moving.ResetInput();
        }

        if (jumping != null)
        {
            jumping.ResetInput();
        }

        player.Body.linearVelocity = Vector2.zero;
        player.Body.position = respawnPosition;
        player.transform.position = respawnPosition;

        if (CameraManager.Instance != null)
        {
            CameraManager.Instance.SnapToTarget();
        }
    }

    // ======== Mobile Input ========

    public void SetMobileLeft(bool _pressed)
    {
        mobileLeftPressed = _pressed;
        ApplyCombinedMoveInput();
    }

    public void SetMobileRight(bool _pressed)
    {
        mobileRightPressed = _pressed;
        ApplyCombinedMoveInput();
    }

    public void SetMobileJump(bool _pressed)
    {
        if (jumping == null || IsGamePaused())
        {
            return;
        }

        jumping.SetJumpInput(_pressed);
    }

    public void ResetMobileInput()
    {
        mobileLeftPressed = false;
        mobileRightPressed = false;
        ApplyCombinedMoveInput();
    }

    private void ApplyCombinedMoveInput()
    {
        if (moving == null || IsGamePaused())
        {
            return;
        }

        float mobileMove = (mobileRightPressed ? 1f : 0f) - (mobileLeftPressed ? 1f : 0f);
        float combined = Mathf.Clamp(keyboardMoveInput + mobileMove, -1f, 1f);
        moving.SetMoveInput(combined);
    }

    private bool IsGamePaused()
    {
        return GameManager.Instance != null && GameManager.Instance.IsPaused;
    }

    // ======== Assign to the Player input event ========

    public void OnMove(InputAction.CallbackContext _context)
    {
        if (IsGamePaused())
        {
            return;
        }

        keyboardMoveInput = _context.ReadValue<Vector2>().x;
        ApplyCombinedMoveInput();
    }

    public void OnJump(InputAction.CallbackContext _context)
    {
        if (jumping == null)
        {
            return;
        }

        //Can not press the jump button while the game is paused
        if (IsGamePaused())
        {
            return;
        }

        jumping.OnJump(_context);
    }
}
