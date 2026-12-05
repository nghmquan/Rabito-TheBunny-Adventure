using UnityEngine;

public class Enemy : Item
{
    [SerializeField] private float speed;

    public float Speed
    {
        get { return speed; }
        set { speed = value; }
    }
}
