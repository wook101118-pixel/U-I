using sung_wook;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class BarrierableWall : MonoBehaviour, IDashBarrierable
{
    private BoxCollider2D triggerCollider2D;
    private Player        player;

    private void Awake()
    {
        triggerCollider2D = GetComponent<BoxCollider2D>();

        if (triggerCollider2D.isTrigger == false)
        {
            triggerCollider2D.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player))
        {
            this.player = player;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (player != null && player.Dash.isDashing)
        {
            Passable();
        }
        else
        {
            Impassable();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        this.player = null;
        Impassable();
    }

    public void Impassable()
    {
        
    }

    public void Passable()
    {
        
    }
}