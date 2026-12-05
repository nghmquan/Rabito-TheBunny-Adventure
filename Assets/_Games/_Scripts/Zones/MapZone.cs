using UnityEngine;

public class MapZone : MonoBehaviour
{
    private Collider2D zoneCollider;

    public Collider2D ZoneCollider
    {
        get
        {
            if(zoneCollider == null)
            {
                zoneCollider = GetComponent<Collider2D>();
            }
            return zoneCollider;
        }
    }
}
