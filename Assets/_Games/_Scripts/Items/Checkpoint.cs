using UnityEngine;

public class Checkpoint : Item
{
    [SerializeField] private Sprite sprite;

    public Sprite Sprite
    {
        get { return sprite; }
    }
}
