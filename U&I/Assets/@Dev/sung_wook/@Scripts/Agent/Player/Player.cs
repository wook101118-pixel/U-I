using UnityEngine;
using System;

namespace sung_wook
{
    public class Player : PlayerAgent
    {
        public AgentInteraction          Interaction     { get; private set; }

        [field: SerializeField]
        public Linker                    Linker          { get; private set; }
        public PlayerGravity             Gravity         { get; private set; }
        public PlayerCopy                Copy            { get; private set; }
        public bool                      IsDead          { get; private set; }

        public event Action              Died;
        public event Action              DeathFinished;

        public override bool             CanControl => canControl && !IsDead;

        protected override bool          IsLinking => Linker != null && Linker.IsLinking;

        private bool                     canControl = true;
        private bool                     interactionHeld;

        [SerializeField]
        private GameObject               followObject;

        public Transform                 cameraFollowObjectTransform;

        private float                    fallSpeedYDampingChangeThreshold;

        protected override void Awake()
        {
            base.Awake();

            InputReader = GetComponent<PlayerInputReader>();
            Interaction = GetComponent<AgentInteraction>();
            Gravity     = GetComponentInChildren<PlayerGravity>();
            Copy        = GetComponentInChildren<PlayerCopy>();

            cameraFollowObject = followObject.GetComponent<CameraFollowObject>();

            fallSpeedYDampingChangeThreshold = CameraManager.Instance.fallSpeedYDampingChangeThreshold;
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            InputReader.OnInteractionKeyPressed += HandleInteractionKeyPressed;
            InputReader.OnLinkerKeyPressed += HandleLinkerKeyPressed;
            InputReader.OnGravityKeyPressed += HandleGravityKeyPressed;
            InputReader.OnCopyKeyPressed += HandleCopyKeyPressed;
            InputReader.OnCopyClearKeyPressed += HandleCopyClearKeyPressed;
        }

        protected override void Update()
        {
            base.Update();

            Interaction.SetIsInteraction(CanControl && interactionHeld);

            CameraManager cameraManager = CameraManager.Instance;

            if (cameraManager.IsLerpingYDamping)
                return;

            float velocityY = Movement.Rigid2D.linearVelocityY * Movement.GravitySign;

            if (velocityY < fallSpeedYDampingChangeThreshold &&
                !cameraManager.LerpedFormPlayerFalling)
            {
                cameraManager.LerpYDamping(true);
            }
            else if (velocityY >= 0f &&
                     cameraManager.LerpedFormPlayerFalling)
            {
                cameraManager.LerpYDamping(false);
            }
        }

        protected override void OnDisable()
        {
            InputReader.OnInteractionKeyPressed -= HandleInteractionKeyPressed;
            InputReader.OnLinkerKeyPressed -= HandleLinkerKeyPressed;
            InputReader.OnGravityKeyPressed -= HandleGravityKeyPressed;
            InputReader.OnCopyKeyPressed -= HandleCopyKeyPressed;
            InputReader.OnCopyClearKeyPressed -= HandleCopyClearKeyPressed;

            Interaction.SetIsInteraction(false);

            base.OnDisable();
        }

        private void HandleInteractionKeyPressed(bool held)
        {
            interactionHeld = CanControl && held && !IsLinking;
            Interaction.SetIsInteraction(interactionHeld);
        }

        protected override void ClearActionRequests()
        {
            base.ClearActionRequests();
            interactionHeld = false;
        }

        protected override void PlaySound(SfxId id)
        {
            SoundManager.Instance.PlaySFX((int)id);
        }

        public void SetControlEnabled(bool enabled, bool cancelDash = false)
        {
            canControl = enabled;

            if (enabled) return;

            ClearActionRequests();

            Movement.SetMoveDir(Vector2.zero);
            Interaction.SetIsInteraction(false);
            Effect.OnFootStepEffect(false);

            if (cancelDash)
            {
                Dash.CancelDash();
            }

            if (!Dash.isDashing)
            {
                Movement.StopImmediately(true, false);
            }
        }

        public void Die()
        {
            if (IsDead) return;

            if (Linker != null) Linker.CancelMove();

            IsDead = true;

            PlaySound(SfxId.Death);
            SetControlEnabled(false, true);

            Movement.Rigid2D.linearVelocity = Vector2.zero;
            Movement.Rigid2D.simulated      = false;

            if (Animation is PlayerAnimation playerAnimation) playerAnimation.SetDead(true);

            Died?.Invoke();
        }

        public void FinishDeath()
        {
            if (IsDead) DeathFinished?.Invoke();
        }

        private void HandleLinkerKeyPressed()
        {
            UseLinker();
        }

        public bool UseLinker()
        {
            if (!CanControl || Linker == null || Linker.IsLinking) return false;
            if (!SkillFileBinding.IsEnabled(SkillType.Linker)) return false;

            if (Linker.HasLinker)
            {
                Linker.MoveToLinker();
                return Linker.IsLinking;
            }

            Linker.InstallLinker();
            return Linker.HasLinker;
        }

        private void HandleGravityKeyPressed()
        {
            if (Gravity == null || Gravity.TryUse()) return;

            if (CanControl && Gravity.CooldownRemaining > 0f && SkillFileBinding.IsEnabled(SkillType.Gravity))
            {
                PlaySound(SfxId.SkillDenied);
            }
        }

        private void HandleCopyKeyPressed()
        {
            if (Copy != null) Copy.TryUse();
        }

        private void HandleCopyClearKeyPressed()
        {
            if (Copy != null && CanControl) Copy.RemoveClone();
        }
    }
}
