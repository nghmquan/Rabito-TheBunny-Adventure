using UnityEngine;

public class ItemDetection : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D _hit)
    {
        Player player = _hit.GetComponentInParent<Player>();

        if(player != null)
        {
            OnPlayerEnter(player);
        }
    }

    protected virtual void OnPlayerEnter(Player player) { }
}
