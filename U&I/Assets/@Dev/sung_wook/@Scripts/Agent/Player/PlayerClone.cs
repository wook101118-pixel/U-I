using UnityEngine;

namespace sung_wook
{
    public class PlayerClone : PlayerAgent
    {
        [SerializeField] private Color color       = new(0.22f, 1f, 0f, 0.55f);
        [SerializeField] private float pulseSpeed  = 3f;
        [SerializeField] private float pulseAmount = 0.15f;

        private Player         owner;
        private SpriteRenderer sprite;

        public override bool CanControl => owner.CanControl;

        protected override void Awake()
        {
            base.Awake();

            owner       = FindFirstObjectByType<Player>();
            InputReader = owner.InputReader;
            sprite      = Renderer.GetComponent<SpriteRenderer>();

            Dash.CopyStats(owner.Dash);
            EffectAnimation.CopyAnimators(owner.EffectAnimation);
            Movement.SetMoveDir(new Vector2(owner.Movement.FacingDirection, 0f));

            foreach (var mine in GetComponentsInChildren<Collider2D>())
            {
                foreach (var theirs in owner.GetComponentsInChildren<Collider2D>())
                {
                    Physics2D.IgnoreCollision(mine, theirs);
                }
            }
        }

        private void LateUpdate()
        {
            Color c = color;
            c.a += Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            sprite.color = c;
        }
    }
}
