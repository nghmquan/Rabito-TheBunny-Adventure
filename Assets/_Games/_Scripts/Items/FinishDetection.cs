using UnityEngine;

public class FinishDetection : ItemDetection
{
    private FinishPoint finishPoint;

    private void Start()
    {
        if (finishPoint == null)
        {
            finishPoint = GetComponentInParent<FinishPoint>();
        }
    }

    protected override void OnPlayerEnter(Player player)
    {
        PlayItemSFX(finishPoint);
        GameManager.Instance.TryFinishLevel(finishPoint.ItemPoint);
    }
}
