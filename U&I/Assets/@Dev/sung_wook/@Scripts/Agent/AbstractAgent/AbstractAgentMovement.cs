using System;
using sung_wook.Utils;
using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class AbstractAgentMovement : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] protected float moveSpeed;
        [field: SerializeField] public float JumpForce { get; protected set; }
        [field: SerializeField] public int JumpChance { get; protected set; }
        [SerializeField] private int maxJumpChance = 1;

        [Header("Ground")]
        [SerializeField] private Collider2D bodyCollider;
        [SerializeField] protected LayerMask groundMask;
        [SerializeField] private float maxGroundAngle = 50f;
        [SerializeField, Min(0f)] private float minLandingAirTime = 0.08f;

        public Rigidbody2D Rigid2D { get; protected set; }
        public Vector2 MoveDir { get; protected set; }
        public float FacingDirection { get; private set; } = 1f;
        public float TargetHorizontalSpeed => MoveDir.x * moveSpeed;
        public Vector3 GroundPoint { get; private set; }
        public bool HasGroundSample => groundStateInitialized;

        protected AbstractAgentDash agentDash;

        private float originalGravityScale;
        private bool skipNextGroundCheck;
        private bool groundStateInitialized;
        private bool jumpAscending;
        private bool landingArmed;
        private float airTime;
        private readonly ContactPoint2D[] groundContacts = new ContactPoint2D[8];

        public NotifyValue<bool> IsGrounded = new();
        public NotifyValue<Vector2> IsMoved = new();

        public event Action OnPhysicsStep;
        public event Action OnLandingGround;

        protected virtual void Awake()
        {
            Rigid2D = GetComponent<Rigidbody2D>();
            agentDash = GetComponentInChildren<AbstractAgentDash>();

            originalGravityScale = Rigid2D.gravityScale;
            skipNextGroundCheck = true;
            SetMaxJumpChance();
        }

        protected void Start()
        {
        }

        protected virtual void FixedUpdate()
        {
            bool wasGrounded = IsGrounded.Value;

            if (CheckGround())
            {
                bool landed = groundStateInitialized && !wasGrounded && IsGrounded.Value && landingArmed;
                groundStateInitialized = true;

                if (IsGrounded.Value)
                {
                    jumpAscending = false;
                    landingArmed = false;
                    airTime = 0f;
                }
                else
                {
                    airTime += Time.fixedDeltaTime;
                    if (airTime >= minLandingAirTime) landingArmed = true;
                }

                if (landed) OnLandingGround?.Invoke();
            }

            OnPhysicsStep?.Invoke();
            agentDash?.TickPhysics(Time.fixedDeltaTime);

            if (agentDash == null || !agentDash.isDashing)
            {
                ApplyHorizontalMovement();
            }
        }

        protected void LateUpdate()
        {
        }

        protected virtual void OnDisable()
        {
            agentDash?.CancelDash();

            MoveDir = Vector2.zero;
            IsGrounded.Value = false;
            Rigid2D.linearVelocityX = 0f;

            skipNextGroundCheck = true;
            groundStateInitialized = false;
            jumpAscending = false;
            landingArmed = false;
            airTime = 0f;
            RestoreGravity();
        }

        private void ApplyHorizontalMovement()
        {
            Rigid2D.linearVelocityX = TargetHorizontalSpeed;
        }

        private bool CheckGround()
        {
            if (skipNextGroundCheck)
            {
                skipNextGroundCheck = false;
                IsGrounded.Value = false;
                return false;
            }

            if (jumpAscending && Rigid2D.linearVelocityY > 0.01f)
            {
                IsGrounded.Value = false;
                return true;
            }

            jumpAscending = false;

            var filter = new ContactFilter2D();
            filter.SetLayerMask(groundMask);
            filter.useTriggers = false;
            filter.SetNormalAngle(90f - maxGroundAngle, 90f + maxGroundAngle);

            int count = bodyCollider.GetContacts(filter, groundContacts);
            IsGrounded.Value = count > 0;

            if (IsGrounded.Value)
            {
                Vector2 point = Vector2.zero;

                for (int i = 0; i < count; i++)
                {
                    point += groundContacts[i].point;
                }

                point /= count;
                GroundPoint = new Vector3(point.x, point.y, transform.position.z);
                SetMaxJumpChance();
            }

            return true;
        }

        public void SetMaxJumpChance()
        {
            JumpChance = Mathf.Max(0, maxJumpChance);
        }

        public void RestoreGravity()
        {
            Rigid2D.gravityScale = originalGravityScale;
        }

        public void ResetAfterTeleport()
        {
            RestoreGravity();
            StopImmediately(true, true);
            SetMaxJumpChance();

            IsGrounded.Value = false;
            skipNextGroundCheck = true;
            groundStateInitialized = false;
            jumpAscending = false;
            landingArmed = false;
            airTime = 0f;
        }

        public void SetMoveDir(Vector2 moveDir)
        {
            MoveDir = moveDir;

            if (moveDir.x != 0f)
            {
                FacingDirection = Mathf.Sign(moveDir.x);
            }
        }

        public void StopImmediately(bool isXStop, bool isYStop)
        {
            if (isXStop)
            {
                MoveDir = new Vector2(0f, MoveDir.y);
                Rigid2D.linearVelocityX = 0f;
            }

            if (isYStop)
            {
                Rigid2D.linearVelocityY = 0f;
            }
        }

        public virtual void Jump(float jumpForce, ForceMode2D mode = ForceMode2D.Impulse)
        {
            TryJump(jumpForce, mode);
        }

        public virtual bool TryJump(float jumpForce, ForceMode2D mode = ForceMode2D.Impulse)
        {
            if (jumpForce <= 0f || JumpChance <= 0)
            {
                return false;
            }

            if (agentDash != null && agentDash.isDashing)
            {
                agentDash.CancelDash();
            }

            RestoreGravity();

            Rigid2D.linearVelocityY = 0f;
            Rigid2D.AddForceY(jumpForce, mode);

            JumpChance--;
            jumpAscending = true;
            landingArmed = true;
            IsGrounded.Value = false;
            skipNextGroundCheck = true;

            return true;
        }

        public bool TryCutJump(float multiplier)
        {
            if (agentDash != null && agentDash.isDashing)
            {
                return false;
            }

            if (Rigid2D.linearVelocityY <= 0f)
            {
                return false;
            }

            Rigid2D.linearVelocityY *= Mathf.Clamp01(multiplier);
            return true;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Collider2D targetCollider = bodyCollider;

            if (targetCollider == null) return;

            Gizmos.color = IsGrounded.Value ? Color.green : Color.yellow;
            Gizmos.DrawWireCube(targetCollider.bounds.center, targetCollider.bounds.size);
        }
#endif
    }
}
