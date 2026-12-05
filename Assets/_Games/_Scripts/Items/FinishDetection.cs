using UnityEngine;

public class FinishDetection : ItemDetection
{
    private FinishPoint finishPoint;
    private AudioManager audioManager;
    private void Start()
    {
        if(finishPoint == null)
        {
            finishPoint = GetComponentInParent<FinishPoint>();
        }

        audioManager = AudioManager.Instance;
    }

    protected override void OnPlayerEnter(Player player)
    {
        audioManager.PlaySoundEffect(audioManager.finishPoint);
        GameManager.Instance.TryFinishLevel(finishPoint.ItemPoint);
    }
}
