using System.Collections.Generic;
using UnityEngine;

public class MapZone : MonoBehaviour
{
    private static readonly List<MapZone> activeZones = new List<MapZone>();
    public static IReadOnlyList<MapZone> ActiveZones => activeZones;

    private Collider2D zoneCollider;

    public Collider2D ZoneCollider
    {
        get
        {
            if (zoneCollider == null)
            {
                zoneCollider = GetComponent<Collider2D>();
            }
            return zoneCollider;
        }
    }

    private void OnEnable()
    {
        if (!activeZones.Contains(this))
        {
            activeZones.Add(this);
        }
    }

    private void OnDisable()
    {
        activeZones.Remove(this);
    }
}
