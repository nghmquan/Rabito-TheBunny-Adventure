using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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
    private float lastDeathTime;

    protected override void Awake()
    {
        base.Awake();
        if(Instance != this)
        {
            return;
        }

        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene _scene, LoadSceneMode _mode)
    {
        if(Instance != this)
        {
            return;
        }

        //Tắt input và bỏ tham chiếu tới Player của scene trước
        playerInput.DeactivateInput();
        player = null;
        moving = null;
        jumping = null;
        lastDeathTime = float.NegativeInfinity;

        //Không phải scene game thì thì không sinh Player, input vẫn tắt
        if(SceneLoad.Instance.GetLevelIndex(_scene.name) < 0)
        {
            return;
        }

        GameManager.Instance.BeginLevel(FindObjectsByType<Coin>().Length);
        InitializePlayer();

        // Bật lại sau khi có Player
        playerInput.ActivateInput();
    }

    private void InitializePlayer()
    {
        StartPoint startPoint = FindAnyObjectByType<StartPoint>();

        if(startPoint == null)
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
    }

    public void SetCheckpoint(Vector3 _postion)
    {
        respawnPosition = _postion;
    }

    [ContextMenu("Test mất mạng")]
    public void KillPlayer()
    {
        if(player == null || Time.time - lastDeathTime < deathCooldown)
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
        player.Body.linearVelocity = Vector2.zero;
        player.Body.position = respawnPosition;
        player.transform.position = respawnPosition;

        if (CameraManager.Instance != null)
        {
            CameraManager.Instance.SnapToTarget();
        }
    }

    // ======== Gán vào event của Player input ========

    public void OnMove(InputAction.CallbackContext _context)
    {
        if(moving != null)
        {
            moving.OnMove(_context);
        }
    }

    public void OnJump(InputAction.CallbackContext _context)
    {
        if(jumping == null)
        {
            return;
        }

        //Đang tạm dừng thì không thể nhấn nút nhảy
        if(_context.performed && Time.timeScale == 0f)
        {
            return;
        }

        jumping.OnJump(_context);
    }
}
