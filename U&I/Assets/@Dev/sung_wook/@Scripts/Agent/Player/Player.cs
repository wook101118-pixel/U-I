using System.Collections;
using UnityEngine;

namespace sung_wook
{
    public class Player : AbstractAgent
    {
        public PlayerInputReader InputReader { get; private set; }
        public AgentInteraction Interaction { get; private set; }
        public bool CanControl { get; private set; } = true;

        [Header("Jump Input")]
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpBufferTime = 0.2f;
        [SerializeField] private float jumpCutMultiplier = 0.65f;

        private float coyoteTimeCounter;
        private float jumpBufferTimeCounter;

        private bool jumpHeld;
        private bool jumpConsumed;
        private bool wasGrounded;
        private bool jumpReleaseRequested;
        private bool dashRequested;
        private bool interactionHeld;

        private Coroutine blinkRoutine;
        
        // private CameraFollowObject cameraFollowObject;
        // [SerializeField]
        // private GameObject         cameraFollowGO;

        protected override void Awake()
        {
            base.Awake();

            InputReader = GetComponent<PlayerInputReader>();
            Interaction = GetComponent<AgentInteraction>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            InputReader.OnJumpPressed += HandleJumpPressed;
            InputReader.OnJumpReleased += HandleJumpReleased;
            InputReader.OnDashPressed += HandleDashPressed;
            InputReader.OnInteraction += HandleInteraction;

            Movement.OnPhysicsStep += HandlePhysicsStep;

            if (blinkRoutine == null)
                blinkRoutine = StartCoroutine(SetBlinkAnim());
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
            InputReader.OnJumpPressed -= HandleJumpPressed;
            InputReader.OnJumpReleased -= HandleJumpReleased;
            InputReader.OnDashPressed -= HandleDashPressed;
            InputReader.OnInteraction -= HandleInteraction;

            Movement.OnPhysicsStep -= HandlePhysicsStep;

            if (blinkRoutine != null)
            {
                StopCoroutine(blinkRoutine);
                blinkRoutine = null;
            }

            ClearActionRequests();
            coyoteTimeCounter = 0f;
            
            Dash.CancelDash();

            Movement.SetMoveDir(Vector2.zero);
            Movement.StopImmediately(true, false);

            Interaction.SetIsInteraction(false);
            Effect.OnFootStepEffect(false);

            base.OnDisable();
        }

        private void HandlePhysicsStep()
        {
            Movement.SetMoveDir(CanControl ? InputReader.moveInput : Vector2.zero);

            UpdateJumpTiming(Time.fixedDeltaTime);
            
            if (Movement.IsGrounded.Value && !Dash.isDashing)
                Dash.SetMaxDashCount();

            if (!CanControl)
            {
                ClearActionRequests();
                coyoteTimeCounter = 0f;
                return;
            }

            TryStartDash();
            TryBufferedJump();
            ApplyJumpRelease();

            jumpBufferTimeCounter = Mathf.Max(0f, jumpBufferTimeCounter - Time.fixedDeltaTime);
        }

        private void HandleInteraction(bool held)
        {
            interactionHeld = CanControl && held;
            
            Interaction.SetIsInteraction(interactionHeld);
        }

        private void HandleJumpPressed()
        {
            if (!CanControl)
                return;

            jumpHeld = true;
            jumpReleaseRequested = false;
            jumpBufferTimeCounter = jumpBufferTime;
        }

        private void HandleJumpReleased()
        {
            jumpHeld = false;

            if (CanControl)
                jumpReleaseRequested = true;
        }

        private void UpdateJumpTiming(float deltaTime)
        {
            bool grounded = Movement.IsGrounded.Value;

            if (grounded && !wasGrounded)
                jumpConsumed = false;

            wasGrounded = grounded;
            
            if (grounded && !jumpConsumed)
            {
                coyoteTimeCounter = coyoteTime;
            }
            else
            {
                coyoteTimeCounter = Mathf.Max(0f, coyoteTimeCounter - deltaTime);
            }
        }

        private void TryBufferedJump()
        {
            if (jumpConsumed || jumpBufferTimeCounter <= 0f)
                return;

            bool allowCoyoteJump = coyoteTimeCounter > 0f;

            if (!Movement.IsGrounded.Value && !allowCoyoteJump)
                return;

            bool jumped = Movement.TryJump(Movement.JumpForce, ForceMode2D.Impulse, allowCoyoteJump);

            if (!jumped)
                return;

            jumpBufferTimeCounter = 0f;
            coyoteTimeCounter = 0f;
            jumpConsumed = true;
            
            if (!jumpHeld)
                jumpReleaseRequested = true;
        }

        private void ApplyJumpRelease()
        {
            if (!jumpReleaseRequested)
                return;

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

            if (Movement.IsGrounded.Value ||
                Movement.Rigid2D.linearVelocityY < 0f)
            {
                jumpReleaseRequested = false;
            }
        }

        private void HandleDashPressed()
        {
            if (CanControl)
                dashRequested = true;
        }

        private void TryStartDash()
        {
            if (!dashRequested)
                return;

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

            if (enabled)
                return;

            ClearActionRequests();
            coyoteTimeCounter = 0f;

            Movement.SetMoveDir(Vector2.zero);
            Interaction.SetIsInteraction(false);
            Effect.OnFootStepEffect(false);
            
            if (cancelDash)
                Dash.CancelDash();

            if (!Dash.isDashing)
                Movement.StopImmediately(true, false);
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