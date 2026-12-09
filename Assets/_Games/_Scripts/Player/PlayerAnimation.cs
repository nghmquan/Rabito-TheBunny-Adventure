using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private PlayerMoving move;
    [SerializeField] private PlayerJumping jump;

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsPaused)
        {
            return;
        }

        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        bool isGround = jump.IsGrounded();
        float velocityY = player.Body.linearVelocity.y;

        bool isIdle = !move.IsMove && isGround;
        bool isRun = move.IsMove && isGround;
        bool isJump = !isGround && velocityY > 0f;
        bool isFall = !isGround && velocityY <= 0f;

        player.Animate.SetBool("isIdle", isIdle);
        player.Animate.SetBool("isRun", isRun);
        player.Animate.SetBool("isJump", isJump);
        player.Animate.SetBool("isFall", isFall);
    }
}
