using sung_wook.Utils;
using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class AbstractAgentMovement : MonoBehaviour
    {
        [SerializeField]
        protected Transform             boxPos;
        [SerializeField]
        protected Vector2               boxSize;
        [SerializeField]
        protected LayerMask             groundMask;
        [SerializeField] 
        protected float                 moveSpeed;
        [field :SerializeField] 
        public float                    JumpForce       { get; protected set;}
        public Rigidbody2D              Rigid2D         { get; protected set;}
        public Vector2                  MoveDir         { get; protected set;}
        public float                    FacingDirection { get; private set; } = 1f; // 추가: 원래 코드 없음 — 마지막 좌우 입력 방향
        public float                    TargetHorizontalSpeed => MoveDir.x * moveSpeed; // 추가: 원래 코드 없음 — 일반 이동으로 복귀할 목표 속도
        protected AbstractAgentDash     agentDash; // 추가: 원래 코드 없음
        public NotifyValue<bool>        IsGrounded = new();
        public NotifyValue<Vector2>     IsMoved  = new();
        
        protected void Awake()
        {
            Rigid2D = GetComponent<Rigidbody2D>();
            agentDash = GetComponentInChildren<AbstractAgentDash>(); // 추가: 원래 코드 없음
        }

        protected void Start()
        {
            
        }
        
        protected void FixedUpdate()
        {
            if (agentDash == null || !agentDash.isDashing) // 추가: 원래 코드 없음 — 대쉬가 속도를 제어하는 동안 일반 이동 차단
            {
                MovementHorizontal(MoveDir.x); // 원래: MovementHorizontal(MoveDir.x); (조건 없이 실행)
            }
            CheckGround();
        }

        protected void LateUpdate()
        {
            
        }
        
        private void MovementHorizontal(float moveDirX)
        {
            Rigid2D.linearVelocityX = moveDirX * moveSpeed; 
        }

        private void CheckGround()
        {
            var col = Physics2D.OverlapBox(boxPos.position, boxSize, 0, groundMask);
            IsGrounded.Value = col != null;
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
        
    #if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (boxPos == null) return;
            
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(boxPos.position, boxSize);
        }
    #endif

        public virtual void Jump(float jumpForce, ForceMode2D mode = ForceMode2D.Impulse)
        {
            // Rigid2D.AddForceY(jumpForce, ForceMode2D.Impulse);
            TryJump(jumpForce, mode, false); // 원래: TryJump(jumpForce, mode); — 기존 일반 점프는 접지 조건 유지
        }
        
        public virtual bool TryJump(
            float jumpForce,
            ForceMode2D mode = ForceMode2D.Impulse, // 원래: ForceMode2D mode = ForceMode2D.Impulse)
            bool allowCoyoteJump = false) // 추가: 원래 코드 없음 — 입력 처리에서 확인한 코요테 점프 권한
        {
            if (agentDash != null && agentDash.isDashing) // 추가: 원래 코드 없음 — 대쉬 중에는 점프를 소모하지 않고 버퍼 유지
            {
                return false; // 추가: 원래 코드 없음
            }
            if (!IsGrounded.Value && !allowCoyoteJump) // 원래: if (!IsGrounded.Value)
            {
                return false; // 점프하지 못했으므로 버퍼 유지
            }

            Rigid2D.linearVelocityY = 0f;
            Rigid2D.AddForceY(jumpForce, mode);

            return true;
        }
        
        public void SetMoveDir(Vector2 moveDir)
        {
            this.MoveDir = moveDir;
            if (moveDir.x != 0f) // 추가: 원래 코드 없음
            {
                FacingDirection = Mathf.Sign(moveDir.x); // 추가: 원래 코드 없음 — 키를 놓아도 마지막 방향 유지
            }
        }
    }
}
