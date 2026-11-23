using UnityEngine;

namespace sung_wook
{  
    public class PlayerDash : AbstractAgentDash, ISkillAbility
    {
        private Player player;

        public SkillType Type              => SkillType.Dash;
        public float     CooldownDuration  => dashingCooldown;
        public int       Charges           => CurrentDashCount;
        public int       MaxCharges        => maxDashCount;

        public bool CanUse =>
            player != null && player.CanControl && SkillFileBinding.IsEnabled(SkillType.Dash) &&
            !isDashing && CooldownRemaining <= 0f && CurrentDashCount > 0;

        protected override void Awake()
        {
            base.Awake();
            player = GetComponentInParent<Player>();
        }

        private void OnEnable()
        {
            if (player != null) SkillAbilities.Register(this);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            SkillAbilities.Unregister(this);
        }

        public bool TryUse()
        {
            return CanUse && player.RequestDash();
        }
    }
}
