using sung_wook;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BarrierableWall : MonoBehaviour, IDashBarrierable
{
    private Collider2D wallCollider;
    private Player     player;
    private Collider2D playerCollider;
    private bool       passable;
    private bool       wasPassing;

    private void Awake()
    {
        wallCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        player = FindFirstObjectByType<Player>();

        if (player == null || !player.TryGetComponent(out playerCollider))
        {
            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        bool inside = wallCollider.bounds.Intersects(playerCollider.bounds);

        if (player.Dash.isDashing || (passable && inside)) Passable();
        else                                               Impassable();

        Bounds core = wallCollider.bounds;
        core.Expand(new Vector3(-0.2f, -0.2f, 0f));

        bool passing = passable && core.Intersects(playerCollider.bounds);

        if (passing && !wasPassing) SoundManager.Instance.PlaySFX((int)SfxId.DashWallPass);

        wasPassing = passing;
    }

    private void OnDisable()
    {
        Impassable();
    }

    public void Passable()
    {
        if (passable) return;

        passable = true;
        Physics2D.IgnoreCollision(playerCollider, wallCollider, true);
    }

    public void Impassable()
    {
        if (!passable) return;

        passable = false;

        if (playerCollider != null && wallCollider != null)
        {
            Physics2D.IgnoreCollision(playerCollider, wallCollider, false);
        }
    }
}
