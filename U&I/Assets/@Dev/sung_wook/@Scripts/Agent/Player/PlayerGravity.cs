using UnityEngine;

namespace sung_wook
{
    public class PlayerGravity : MonoBehaviour, ISkillAbility
    {
        [SerializeField] private float cooldown = 0.5f;

        private Player  player;
        private float   cooldownRemaining;
        private bool    isFlipped;

        private static Vector2? defaultGravity;

        public SkillType Type              => SkillType.Gravity;
        public float     CooldownRemaining => cooldownRemaining;
        public float     CooldownDuration  => cooldown;
        public int       Charges           => -1;
        public int       MaxCharges        => -1;

        public bool CanUse =>
            player.CanControl && cooldownRemaining <= 0f && SkillFileBinding.IsEnabled(SkillType.Gravity);

        private void Awake()
        {
            player = GetComponentInParent<Player>();

            defaultGravity ??= Physics2D.gravity.y > 0f ? -Physics2D.gravity : Physics2D.gravity;
            Physics2D.gravity = defaultGravity.Value;
        }

        private void OnEnable()
        {
            SkillAbilities.Register(this);
        }

        private void OnDisable()
        {
            SkillAbilities.Unregister(this);
        }

        private void OnDestroy()
        {
            Physics2D.gravity = defaultGravity.Value;
        }

        private void Update()
        {
            if (cooldownRemaining > 0f) cooldownRemaining = Mathf.Max(0f, cooldownRemaining - Time.deltaTime);

            if (isFlipped && !SkillFileBinding.IsEnabled(SkillType.Gravity)) Flip();
        }

        public bool TryUse()
        {
            if (!CanUse) return false;

            Flip();
            cooldownRemaining = cooldown;
            return true;
        }

        private void Flip()
        {
            isFlipped         = !isFlipped;
            Physics2D.gravity = -Physics2D.gravity;
            SoundManager.Instance.PlaySFX((int)SfxId.GravityFlip);

            if (!player.Dash.isDashing) player.Movement.RestoreGravity();

            foreach (var body in FindObjectsByType<Rigidbody2D>(FindObjectsSortMode.None)) body.WakeUp();
        }
    }
}
