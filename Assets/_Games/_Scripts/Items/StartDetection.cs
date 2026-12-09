using UnityEngine;

public class StartDetection : MonoBehaviour
{
    private Animator animate;

    private void Start()
    {
        if(animate == null)
        {
            animate = GetComponent<Animator>();
        }
    }

    private void OnTriggerEnter2D(Collider2D _hit)
    {
        Player player = _hit.GetComponentInParent<Player>();

        if(player != null)
        {
            animate.SetBool("isHit", true);
        }
    }
}
