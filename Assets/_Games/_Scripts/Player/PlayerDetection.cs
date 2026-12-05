using System.Collections.Generic;
using UnityEngine;

public class PlayerDetection : MonoBehaviour
{
    [SerializeField] private Player player;
    private AudioManager audioManager;

    private void Start()
    {
        audioManager = AudioManager.Instance;

        if(player == null)
        {
            player = GetComponentInParent<Player>();
        }
    }

    private void OnTriggerEnter2D(Collider2D _hit)
    {
        CheckGameObjectCollider(_hit.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D _hit)
    {
        CheckGameObjectCollider(_hit.gameObject);
    }

    private void CheckGameObjectCollider(GameObject _gameObject)
    {
        Item item = _gameObject.GetComponentInParent<Item>();

        if(item == null || !player.TagItemsList.Contains(item.TagGameObject))
        {
            return;
        }

        if(item.TagGameObject == "Trap" || item.TagGameObject == "Enemy")
        {
            audioManager.PlaySoundEffect(audioManager.playerDeath);
            PlayerControl.Instance.KillPlayer();
        }

        if(item.TagGameObject == "Small")
        {
            player.transform.localScale = new Vector3(0.5f,0.5f,1);
        }

        else if(item.TagGameObject == "Big")
        {
            player.transform.localScale = new Vector3(1, 1, 1);
        }
    }
}
