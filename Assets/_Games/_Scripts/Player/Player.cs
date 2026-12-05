using UnityEngine;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    [SerializeField] private List<string> tagItemsList;
    
    private Rigidbody2D body;
    private Animator animate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializePlayer();
    }

    private void InitializePlayer()
    {
        if(body == null)
        {
            body = GetComponent<Rigidbody2D>();
        }

        if(animate == null)
        {
            animate = GetComponentInChildren<Animator>();
        }
    }

    public List<string> TagItemsList
    {
        get { return tagItemsList;  }
        set { tagItemsList = value; }
    }

    public Rigidbody2D Body
    {
        get { return body; }
        set { body = value; }
    }

    public Animator Animate
    {
        get { return animate; }
        set { animate = value; }
    }
}
