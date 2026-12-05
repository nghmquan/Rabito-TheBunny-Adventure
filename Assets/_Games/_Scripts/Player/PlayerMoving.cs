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
        CheckPlayerMove();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void OnDisable()
    {
        moveInput = 0f;   
    }

    // Gán vào event Move của Player Input ở Inpsector
    public void OnMove(InputAction.CallbackContext _context)
    {
        moveInput = _context.ReadValue<Vector2>().x;
    }

    // Hàm lấy hướng di chuyển của Player
    private float GetInputDirection()
    {
        return moveInput;
    }

    // Hàm kiểm tra trạng thái di chuyển của Player
    private void CheckPlayerMove()
    {
        // Đang tạm dừng thì không di chuyển được nhân vật
        if(Time.timeScale == 0f)
        {
            return;
        }

        inputMove = GetInputDirection();
        isMove = inputMove != 0f;

        // Nếu player di chuyển sang trái thì xoay player 180 độ, nếu di chuyển sang phải thì xoay về 0 độ
        if(inputMove < 0f)
        {
            player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }else if(inputMove > 0f)
        {
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }

    // Hàm di chuyển của Player (đặt trong FixedUpdate để xử lý vật lý)
    private void Move()
    {
        // Vận tóc của muc tiêu chạy theo hướng đã nhấn phím nhưng vẫn giữ trục Y
        Vector2 target = new Vector2(inputMove * speed, player.Body.linearVelocity.y);

        // Khi giữ phím trả về accleration, khi nhả phím trả về deceleration
        float rate = isMove ? acceleration : deceleration;

        player.Body.linearVelocity = Vector2.MoveTowards(player.Body.linearVelocity, target, rate * Time.fixedDeltaTime);
    }

    public bool IsMove
    {
        get { return isMove;}
        set { isMove = value;}
    }
}
