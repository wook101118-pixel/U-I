using System;
using sung_wook.Utils;
using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class AbstractAgentMovement : MonoBehaviour
    {
        #region Fields
        [Header("Movement")]
        [SerializeField] 
        protected float                     moveSpeed;

        [field: SerializeField]
        public float                        JumpForce { get; protected set; }

        [field: SerializeField]
        public int                          JumpChance { get; protected set; }

        [SerializeField] 
        private int                         maxJumpChance = 1;
        
        [Header("Ground")]
        [SerializeField] 
        private Collider2D                  bodyCollider;
        [SerializeField] 
        protected LayerMask                 groundMask;
        [SerializeField] 
        private float                       maxGroundAngle = 50f;
        [SerializeField, Min(0f)]
        private float                       minLandingAirTime = 0.08f;

        [Header("Slope")]
        [SerializeField, Min(0f)] 
        private float                       groundSnapDistance = 0.08f;
        [SerializeField, Min(0f)] 
        private float                       groundSnapSkin     = 0.005f;

        [Header("Bridge")]
        [SerializeField] 
        private LayerMask                   bridgeMask;
        public bool                         IsBridge { get; protected set; }

        public Rigidbody2D                  Rigid2D { get; protected set; }
        public Vector2                      MoveDir { get; protected set; }

        public float                        FacingDirection { get; private set; } = 1f;
        public float                        TargetHorizontalSpeed => MoveDir.x * moveSpeed;

        public Vector3                      GroundPoint { get; private set; }
        public bool                         HasGroundSample => groundStateInitialized;

        protected AbstractAgentDash         agentDash;

        protected float                     originalGravityScale;
        private bool                        skipNextGroundCheck;
        private bool                        groundStateInitialized;
        private bool                        jumpAscending;
        private bool                        landingArmed;
        private float                       airTime;

        private Vector2                     groundNormal = Vector2.up;
        private float                       groundSnapGap;
        private Collider2D                  snappedGroundCollider;

        private readonly ContactPoint2D[]   groundContacts = new ContactPoint2D[8];

        private readonly RaycastHit2D[]     groundCastHits = new RaycastHit2D[8];
        public virtual float                GravitySign => Physics2D.gravity.y > 0f ? -1f : 1f;
        public Vector2                      UpDirection => new(0f, GravitySign);

        public NotifyValue<bool>            IsGrounded = new();
        public NotifyValue<Vector2>         IsMoved = new();

        public event Action                 OnPhysicsStep;
        public event Action                 OnLandingGround;
        

        #endregion

        protected virtual void Awake()
        {
            Rigid2D = GetComponent<Rigidbody2D>();
            agentDash = GetComponentInChildren<AbstractAgentDash>();

            originalGravityScale = Rigid2D.gravityScale;
            skipNextGroundCheck = true;

            SetMaxJumpChance();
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

                    if (airTime >= minLandingAirTime)
                    {
                        landingArmed = true;
                    }
                }

                if (landed)
                {
                    OnLandingGround?.Invoke();
                }
            }

            CheckBridge();

            OnPhysicsStep?.Invoke();

            agentDash?.TickPhysics(Time.fixedDeltaTime);

            if (agentDash == null || !agentDash.isDashing)
            {
                ApplyHorizontalMovement();
            }
        }

        protected virtual void OnDisable()
        {
            agentDash?.CancelDash();

            MoveDir = Vector2.zero;
            IsGrounded.Value = false;
            Rigid2D.linearVelocityX = 0f;

            ResetGroundState();
            RestoreGravity();
        }

        private void ResetGroundState()
        {
            skipNextGroundCheck = true;
            groundStateInitialized = false;
            jumpAscending = false;
            landingArmed = false;
            airTime = 0f;

            groundNormal = UpDirection;
            groundSnapGap = 0f;
            snappedGroundCollider = null;
        }

        private void ApplyHorizontalMovement()
        {
            float velocityX = TargetHorizontalSpeed;
            Rigid2D.linearVelocityX = velocityX;

            if (!IsGrounded.Value || jumpAscending || skipNextGroundCheck)
            {
                return;
            }

            float dt = Time.fixedDeltaTime;

            float normalY = Mathf.Abs(groundNormal.y) < 0.001f ? 0.001f * GravitySign : groundNormal.y;
            float velocityY = -groundNormal.x / normalY * velocityX;

            velocityY -= GravitySign * groundSnapGap / dt;

            velocityY -=  Physics2D.gravity.y * Rigid2D.gravityScale * dt;

            Rigid2D.linearVelocity = new Vector2(velocityX, velocityY);
        }
        

        private bool CheckGround()
        {
            bool wasGrounded = IsGrounded.Value;
            
            groundNormal = UpDirection;
            groundSnapGap = 0f;
            snappedGroundCollider = null;
            
            if (skipNextGroundCheck)
            {
                skipNextGroundCheck = false;
                IsGrounded.Value = false;
                return false;
            }
            
            if (jumpAscending && Rigid2D.linearVelocityY * GravitySign > 0.01f)
            {
                IsGrounded.Value = false;
                return true;
            }
            
            jumpAscending = false;
            
            var filter = new ContactFilter2D();
            filter.SetLayerMask(groundMask);
            filter.useTriggers = false;
            SetGroundNormalAngle(ref filter);
            
            int count = CountEnabledContacts(bodyCollider.GetContacts(filter, groundContacts));
            bool grounded = count > 0;
            
            if (grounded)
            {
                Vector2 point = Vector2.zero;
                Vector2 normal = Vector2.zero;
            
                for (int i = 0; i < count; i++)
                {
                    point += groundContacts[i].point;
                    normal += groundContacts[i].normal;
                }
            
                point /= count;
                groundNormal = normal.normalized;
            
                GroundPoint = new Vector3(point.x, point.y, transform.position.z);
            }
            else if (wasGrounded && (agentDash == null || !agentDash.isDashing) &&
                TryGetSnapGround(out RaycastHit2D hit))
            {
                grounded = true;
                groundNormal = hit.normal;
                snappedGroundCollider = hit.collider;
            
                groundSnapGap = Mathf.Max(
                    0f,
                    hit.distance - groundSnapSkin
                );
            
                GroundPoint = new Vector3(hit.point.x, hit.point.y, transform.position.z);
            }
            
            IsGrounded.Value = grounded;
            
            if (grounded)
            {
                SetMaxJumpChance();
            }
            
            return true;
        }
        private int CountEnabledContacts(int count)
        {
            int enabled = 0;

            for (int i = 0; i < count; i++)
            {
                if (groundContacts[i].enabled) groundContacts[enabled++] = groundContacts[i];
            }

            return enabled;
        }

        private bool TryGetSnapGround(out RaycastHit2D groundHit)
        {
            groundHit = default;

            var filter = new ContactFilter2D();
            filter.SetLayerMask(groundMask);
            filter.useTriggers = false;

            int count = bodyCollider.Cast(
                -UpDirection,
                filter,
                groundCastHits,
                groundSnapDistance,
                true
            );

            float minNormalY =
                Mathf.Cos(maxGroundAngle * Mathf.Deg2Rad);

            float nearestDistance = float.PositiveInfinity;
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                RaycastHit2D hit = groundCastHits[i];

                if (hit.collider == null || hit.rigidbody == Rigid2D) continue;
                if (hit.distance <= 0f || hit.distance >= nearestDistance) continue;
                if (hit.normal.y * GravitySign < minNormalY) continue;

                nearestDistance = hit.distance;
                groundHit = hit;
                found = true;
            }

            return found;
        }

        private void CheckBridge()
        {
            var filter = new ContactFilter2D();
            filter.SetLayerMask(bridgeMask);
            filter.useTriggers = false;
            SetGroundNormalAngle(ref filter);

            int count = bodyCollider.GetContacts(filter, groundContacts);

            bool snappedToBridge =IsGrounded.Value && snappedGroundCollider != null && 
                                  (bridgeMask.value & (1 << snappedGroundCollider.gameObject.layer)) != 0;

            IsBridge = !(count > 0 || snappedToBridge);
        }

        private void SetGroundNormalAngle(ref ContactFilter2D filter)
        {
            float center = GravitySign > 0f ? 90f : 270f;
            filter.SetNormalAngle(center - maxGroundAngle, center + maxGroundAngle);
        }

        public void SetMaxJumpChance()
        {
            JumpChance = Mathf.Max(0, maxJumpChance);
        }

        public virtual void RestoreGravity()
        {
            Rigid2D.gravityScale = originalGravityScale;
        }

        public void ResetAfterTeleport()
        {
            RestoreGravity();
            StopImmediately(true, true);
            SetMaxJumpChance();

            IsGrounded.Value = false;
            ResetGroundState();
        }

        public void ReleaseGround()
        {
            IsGrounded.Value    = false;
            skipNextGroundCheck = true;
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

        public virtual void Jump(
            float jumpForce,
            ForceMode2D mode = ForceMode2D.Impulse)
        {
            TryJump(jumpForce, mode);
        }

        public virtual bool TryJump(
            float jumpForce,
            ForceMode2D mode = ForceMode2D.Impulse)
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
            Rigid2D.AddForceY(jumpForce * GravitySign, mode);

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

            if (Rigid2D.linearVelocityY * GravitySign <= 0f)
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

            if (targetCollider == null)
            {
                return;
            }

            Gizmos.color = IsGrounded.Value ? Color.green : Color.yellow;

            Gizmos.DrawWireCube(targetCollider.bounds.center, targetCollider.bounds.size);
        }
#endif
    }
}