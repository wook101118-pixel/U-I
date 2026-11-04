using sung_wook.Utils;
using UnityEngine;
using System;

namespace sung_wook
{
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class AbstractAgentMovement : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] 
        protected float                 moveSpeed;
        [field :SerializeField] 
        public float                    JumpForce       { get; protected set;}
        
        [Header("Ground")]
        [SerializeField]
        private Collider2D              bodyCollider;
        [SerializeField]
        protected LayerMask             groundMask;
        [SerializeField]
        private float                   maxGroundAngle = 50f;
        public Rigidbody2D              Rigid2D         { get; protected set;}
        public Vector2                  MoveDir         { get; protected set;}
        public float                    FacingDirection { get; private set; } = 1f; 
        public float                    TargetHorizontalSpeed => MoveDir.x * moveSpeed;
        protected AbstractAgentDash     agentDash; 
        
        public NotifyValue<bool>        IsGrounded = new();
        public NotifyValue<Vector2>     IsMoved    = new();

        public event Action             OnPhysicsStep;
        
        protected virtual void Awake()
        {
            Rigid2D = GetComponent<Rigidbody2D>();
            agentDash = GetComponentInChildren<AbstractAgentDash>(); 
        }

        protected void Start()
        {
            
        }
        
        protected void FixedUpdate()
        {
            CheckGround();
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
        }

        private void ApplyHorizontalMovement()
        {
            Rigid2D.linearVelocityX = TargetHorizontalSpeed;
        }
        
        private void CheckGround()
        {
            if (Rigid2D.linearVelocityY > 0.01f)
            {
                IsGrounded.Value = false;
                return;
            }

            var fillter = new ContactFilter2D();
            
            fillter.SetLayerMask(groundMask);
            fillter.useTriggers = false;
            
            fillter.SetNormalAngle(90f - maxGroundAngle, 90f + maxGroundAngle);

            IsGrounded.Value = bodyCollider.IsTouching(fillter);
        }
        
        public void SetMoveDir(Vector2 moveDir)
        {
            this.MoveDir = moveDir;
            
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
                Rigid2D.linearVelocityX = 0;
            }
            
            if(isYStop)
            {
                Rigid2D.linearVelocityY = 0;
            }
        }
        
        public virtual void Jump(float jumpForce, ForceMode2D mode = ForceMode2D.Impulse)
        {
            TryJump(jumpForce, mode, false); 
        }
        
        public virtual bool TryJump(float jumpForce, ForceMode2D mode = ForceMode2D.Impulse, bool allowCoyoteJump = false) 
        {
            if (jumpForce <= 0f)
            {
                return false;
            }
            
            if (agentDash.isDashing)
            {
                return false;
            }

            if (!IsGrounded.Value && !allowCoyoteJump)
            {
                return false;
            }
            
            Rigid2D.linearVelocityY = 0f;
            Rigid2D.AddForceY(jumpForce, mode);

            IsGrounded.Value = false;

            return true;
        }

        public bool TryCutJump(float multiplier)
        {
            if (agentDash.isDashing)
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
