using UnityEngine;

public class StrawberryDetection : ItemDetection
{
    private Strawberry strawberry;

    private void Start()
    {
        if (strawberry == null)
        {
            strawberry = GetComponentInParent<Strawberry>();
        }
    }

    protected override void OnPlayerEnter(Player player)
    {
        if (isCollected || strawberry.IsActive)
        {
            return;
        }

        strawberry.IsActive = true;

        PlayItemSFX(strawberry);
        GameManager.Instance.TryAddLife();
        GameManager.Instance.AddScore(strawberry.ItemPoint);
        StartCollect(strawberry);
    }
}
