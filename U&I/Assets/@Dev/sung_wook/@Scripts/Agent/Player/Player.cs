using System.Collections;
using UnityEngine;

namespace sung_wook
{
    public class Player : AbstractAgent
    {
        public PlayerInputReader InputReader { get; private set; }
        public AgentInteraction Interaction { get; private set; }
        public PlayerJumpEffectAnimation EffectAnimation { get; private set; }

        [field: SerializeField] public Linker Linker { get; private set; }
        public bool CanControl { get; private set; } = true;

        [Header("Jump Input")]
        [SerializeField] private float jumpBufferTime = 0.2f;
        [SerializeField] private float jumpCutMultiplier = 0.65f;

        private float jumpBufferTimeCounter;
        private bool jumpHeld;
        private bool jumpReleaseRequested;
        private bool dashRequested;
        private bool interactionHeld;
        private Coroutine blinkRoutine;

        protected override void Awake()
        {
            base.Awake();

            InputReader = GetComponent<PlayerInputReader>();
            Interaction = GetComponent<AgentInteraction>();
            EffectAnimation = GetComponentInChildren<PlayerJumpEffectAnimation>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            InputReader.OnJumpKeyPressed += HandleJumpKeyPressed;
            InputReader.OnJumpKeyReleased += HandleJumpKeyReleased;
            InputReader.OnDashKeyPressed += HandleDashKeyPressed;
            InputReader.OnInteractionKeyPressed += HandleInteractionKeyPressed;
            InputReader.OnLinkerKeyPressed += HandleLinkerKeyPressed;

            Movement.OnLandingGround += HandlerOnLading;
            Movement.OnPhysicsStep += HandlePhysicsStep;

            if (blinkRoutine == null)
            {
                blinkRoutine = StartCoroutine(SetBlinkAnim());
            }
        }

        protected override void Update()
        {
            base.Update();

            Interaction.SetIsInteraction(CanControl && interactionHeld);
            SetEffect();

            if (!Dash.isDashing)
            {
                Animation.SetAnimatorParameter(this);
                Renderer.FlipX(this);
            }
        }

        protected override void OnDisable()
        {
            InputReader.OnJumpKeyPressed -= HandleJumpKeyPressed;
            InputReader.OnJumpKeyReleased -= HandleJumpKeyReleased;
            InputReader.OnDashKeyPressed -= HandleDashKeyPressed;
            InputReader.OnInteractionKeyPressed -= HandleInteractionKeyPressed;
            InputReader.OnLinkerKeyPressed -= HandleLinkerKeyPressed;

            Movement.OnLandingGround -= HandlerOnLading;
            Movement.OnPhysicsStep -= HandlePhysicsStep;

            if (blinkRoutine != null)
            {
                StopCoroutine(blinkRoutine);
                blinkRoutine = null;
            }

            ClearActionRequests();
            Dash.CancelDash();

            Movement.SetMoveDir(Vector2.zero);
            Movement.StopImmediately(true, false);

            Interaction.SetIsInteraction(false);
            Effect.OnFootStepEffect(false);

            base.OnDisable();
        }

        private void HandlerOnLading()
        {
            if (CanControl)
            {
                EffectAnimation.LandingHandler(Movement.GroundPoint);
            }
        }

        private void HandlePhysicsStep()
        {
            Movement.SetMoveDir(CanControl ? InputReader.moveInput : Vector2.zero);

            if (Movement.IsGrounded.Value && !Dash.isDashing)
            {
                Dash.SetMaxDashCount();
            }

            if (!CanControl)
            {
                ClearActionRequests();
                return;
            }

            if (!Movement.HasGroundSample) return;

            if (TryBufferedJump())
            {
                dashRequested = false;
            }
            else
            {
                TryStartDash();
            }

            ApplyJumpRelease();
            jumpBufferTimeCounter = Mathf.Max(0f, jumpBufferTimeCounter - Time.fixedDeltaTime);
        }

        private void HandleInteractionKeyPressed(bool held)
        {
            interactionHeld = CanControl && held;
            Interaction.SetIsInteraction(interactionHeld);
        }

        private void HandleJumpKeyPressed()
        {
            if (!CanControl) return;

            jumpHeld = true;
            jumpReleaseRequested = false;
            jumpBufferTimeCounter = Mathf.Max(jumpBufferTime, Time.fixedDeltaTime);
        }

        private void HandleJumpKeyReleased()
        {
            jumpHeld = false;

            if (CanControl)
            {
                jumpReleaseRequested = true;
            }
        }

        private bool TryBufferedJump()
        {
            if (jumpBufferTimeCounter <= 0f) return false;

            bool wasGrounded = Movement.IsGrounded.Value;
            Vector3 groundPoint = Movement.GroundPoint;
            bool jumped = Movement.TryJump(Movement.JumpForce, ForceMode2D.Impulse);

            if (!jumped) return false;

            if (wasGrounded)
            {
                EffectAnimation.JumpHandler(groundPoint);
            }

            jumpBufferTimeCounter = 0f;

            if (!jumpHeld)
            {
                jumpReleaseRequested = true;
            }

            return true;
        }

        private void ApplyJumpRelease()
        {
            if (!jumpReleaseRequested) return;

            if (Dash.isDashing)
            {
                jumpReleaseRequested = false;
                return;
            }

            if (Movement.TryCutJump(jumpCutMultiplier))
            {
                jumpReleaseRequested = false;
                return;
            }

            if (Movement.IsGrounded.Value || Movement.Rigid2D.linearVelocityY <= 0f)
            {
                jumpReleaseRequested = false;
            }
        }

        private void HandleDashKeyPressed()
        {
            if (CanControl)
            {
                dashRequested = true;
            }
        }

        private void TryStartDash()
        {
            if (!dashRequested) return;

            dashRequested = false;
            Dash.StartDash();
        }

        private void ClearActionRequests()
        {
            jumpBufferTimeCounter = 0f;
            jumpReleaseRequested = false;
            dashRequested = false;
            interactionHeld = false;
            jumpHeld = false;
        }

        public void SetControlEnabled(bool enabled, bool cancelDash = false)
        {
            CanControl = enabled;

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

        private void HandleLinkerKeyPressed()
        {
            if (!CanControl || Linker == null || Linker.IsLinking) return;

            if (Linker.HasLinker)
                Linker.MoveToLinker();
            else
                Linker.InstallLinker();
        }

        private void SetEffect()
        {
            bool showFootstep =
                CanControl &&
                Movement.MoveDir.x != 0f &&
                Movement.IsGrounded.Value &&
                !Dash.isDashing;

            Effect.OnFootStepEffect(showFootstep);
        }

        private IEnumerator SetBlinkAnim()
        {
            var wait = new WaitForSeconds(2f);

            while (true)
            {
                yield return wait;
                Animation.SetBlink();
            }
        }
    }
}