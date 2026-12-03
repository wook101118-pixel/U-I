using System.Collections;
using UnityEngine;

namespace sung_wook
{
    public abstract class PlayerAgent : AbstractAgent
    {
        public PlayerInputReader         InputReader     { get; protected set; }
        public PlayerJumpEffectAnimation EffectAnimation { get; private set; }

        public abstract bool             CanControl      { get; }

        [SerializeField]
        private int                      weight = 1;

        [Header("Jump Input")]
        [SerializeField]
        private float                    jumpBufferTime = 0.2f;
        [SerializeField]
        private float                    jumpCutMultiplier = 0.65f;

        private float                    jumpBufferTimeCounter;
        private bool                     jumpHeld;
        private bool                     jumpReleaseRequested;
        private bool                     dashRequested;
        private Coroutine                blinkRoutine;
        private Collider2D               body;
        private float                    gravitySign = 1f;

        protected CameraFollowObject     cameraFollowObject;

        protected virtual bool           IsLinking => false;

        protected override void Awake()
        {
            base.Awake();

            EffectAnimation = GetComponentInChildren<PlayerJumpEffectAnimation>();
            body            = GetComponent<Collider2D>();

            gameObject.AddComponent<WeightSource>().Weight = weight;
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            InputReader.OnJumpKeyPressed += HandleJumpKeyPressed;
            InputReader.OnJumpKeyReleased += HandleJumpKeyReleased;
            InputReader.OnDashKeyPressed += HandleDashKeyPressed;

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

            if (Movement.GravitySign != gravitySign) FlipBody();

            SetEffect();

            if (!Dash.isDashing && !IsLinking)
            {
                Animation.SetAnimatorParameter(this);
                Renderer.FlipX(this, cameraFollowObject);
            }
        }

        protected override void OnDisable()
        {
            InputReader.OnJumpKeyPressed -= HandleJumpKeyPressed;
            InputReader.OnJumpKeyReleased -= HandleJumpKeyReleased;
            InputReader.OnDashKeyPressed -= HandleDashKeyPressed;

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

            Effect.OnFootStepEffect(false);

            base.OnDisable();
        }

        private void FlipBody()
        {
            gravitySign = Movement.GravitySign;

            float   centerY  = body.bounds.center.y;
            Vector3 scale    = transform.localScale;
            Vector3 position = transform.position;

            transform.localScale = new Vector3(scale.x, -scale.y, scale.z);
            transform.position   = new Vector3(position.x, 2f * centerY - position.y, position.z);

            Movement.ResetAfterTeleport();
        }

        private void HandlerOnLading()
        {
            if (CanControl)
            {
                EffectAnimation.LandingHandler(Movement.GroundPoint);
                PlaySound(SfxId.Land);
            }
        }

        protected virtual void PlaySound(SfxId id)
        {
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

            PlaySound(SfxId.Jump);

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

            if (Movement.IsGrounded.Value || Movement.Rigid2D.linearVelocityY * Movement.GravitySign <= 0f)
            {
                jumpReleaseRequested = false;
            }
        }

        private void HandleDashKeyPressed()
        {
            RequestDash();
        }

        public bool RequestDash()
        {
            if (!CanControl || !SkillFileBinding.IsEnabled(SkillType.Dash)) return false;

            dashRequested = true;
            return true;
        }

        private void TryStartDash()
        {
            if (!dashRequested) return;

            dashRequested = false;

            if (Dash.StartDash())                 PlaySound(SfxId.Dash);
            else if (Dash.CooldownRemaining > 0f) PlaySound(SfxId.SkillDenied);
        }

        protected virtual void ClearActionRequests()
        {
            jumpBufferTimeCounter = 0f;
            jumpReleaseRequested = false;
            dashRequested = false;
            jumpHeld = false;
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