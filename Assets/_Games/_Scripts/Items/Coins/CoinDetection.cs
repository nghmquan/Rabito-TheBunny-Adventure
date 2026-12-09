using UnityEngine;

public class CoinDetection : ItemDetection
{
    private Coin coin;
    private GameManager gameManager;

    private void Start()
    {
        if (coin == null)
        {
            coin = GetComponentInParent<Coin>();
        }
        gameManager = GameManager.Instance;
    }

    protected override void OnPlayerEnter(Player player)
    {
        if (isCollected)
        {
            return;
        }

        gameManager.CollectCoin();
        PlayItemSFX(coin);
        gameManager.AddScore(coin.ItemPoint);
        StartCollect(coin);
    }
}
