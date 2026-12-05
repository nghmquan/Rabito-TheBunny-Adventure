using UnityEngine;

public class CheckpointDetection : ItemDetection
{
    private Checkpoint checkpoint;
    private AudioManager audioManager;

    private void Start()
    {
        if (checkpoint == null) 
        {
            checkpoint = GetComponentInParent<Checkpoint>();
        }

        audioManager = AudioManager.Instance;
    }

    protected override void OnPlayerEnter(Player player)
    {
        if (checkpoint.IsActive)
        {
            return;
        }

        checkpoint.IsActive = true;
        PlayerControl.Instance.SetCheckpoint(checkpoint.transform.position);
        audioManager.PlaySoundEffect(audioManager.checkPoint);
        GameManager.Instance.AddScore(checkpoint.ItemPoint);
    }
}
