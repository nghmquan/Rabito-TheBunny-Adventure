using UnityEngine;

public class CoinDetection : ItemDetection
{
    private Coin coin;
    [SerializeField] private bool isCollected;
    private AudioManager audioManager;

    private void Start()
    {
        if (coin == null)
        {
            coin = GetComponentInParent<Coin>();
        }
        audioManager = AudioManager.Instance;
    }

    protected override void OnPlayerEnter(Player player)
    {
        if (isCollected)
        {
            return;
        }

        isCollected = true;

        GameManager.Instance.CollectCoin();
        audioManager.PlaySoundEffect(audioManager.collectItem);
        GameManager.Instance.AddScore(coin.ItemPoint);
        coin.gameObject.SetActive(false);
        //Destroy(coin.gameObject);
    }
}
