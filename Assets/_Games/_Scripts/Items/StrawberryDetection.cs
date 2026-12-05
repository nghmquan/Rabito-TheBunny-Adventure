using UnityEngine;

public class StrawberryDetection : ItemDetection
{
    private Strawberry strawberry;
    private AudioManager audioManager;

    private void Start()
    {
        if(strawberry == null)
        {
            strawberry = GetComponentInParent<Strawberry>();
        }

        audioManager = AudioManager.Instance;
    }

    protected override void OnPlayerEnter(Player player)
    {
        if (strawberry.IsActive)
        {
            return;
        }

        strawberry.IsActive = true;

        GameManager.Instance.TryAddLife();
        GameManager.Instance.AddScore(strawberry.ItemPoint);
        audioManager.PlaySoundEffect(audioManager.collectItem);
        strawberry.gameObject.SetActive(false);
    }
}
