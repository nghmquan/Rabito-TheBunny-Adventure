using UnityEngine;

public class CheckpointDetection : ItemDetection
{
    private const string HitParameter = "isHit";

    [SerializeField] private SpriteRenderer spriteRenderer;

    private Checkpoint checkpoint;
    private Animator animator;

    private void Start()
    {
        if (checkpoint == null)
        {
            checkpoint = GetComponentInParent<Checkpoint>();
        }

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    protected override void OnPlayerEnter(Player player)
    {
        if (checkpoint == null || checkpoint.IsActive)
        {
            return;
        }

        checkpoint.IsActive = true;

        PlayerControl.Instance.SetCheckpoint(checkpoint.transform.position);
        PlayItemSFX(checkpoint);
        GameManager.Instance.AddScore(checkpoint.ItemPoint);

        SetAnimatorBool(animator, HitParameter, true);
    }

    public override void OnAnimationExit(string _nameAnimation)
    {
        if (checkpoint == null || !checkpoint.IsActive || _nameAnimation != HitParameter)
        {
            return;
        }

        SetAnimatorBool(animator, HitParameter, false);

        if (animator != null)
        {
            animator.enabled = false;
        }

        if (spriteRenderer != null && checkpoint.Sprite != null)
        {
            spriteRenderer.sprite = checkpoint.Sprite;
        }
    }
}
