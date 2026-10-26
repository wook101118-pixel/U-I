using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class AbstractAgentMovement : MonoBehaviour
    {
        protected Camera                _mainCamera;
        protected Vector2               _minLimit;
        protected Vector2               _maxLimit;
        [SerializeField]
        protected float                 offset = 0.5f;
        
        [SerializeField]
        protected Transform             boxPos;
        [SerializeField]
        protected Vector2               boxSize;
        [SerializeField]
        protected LayerMask             groundMask;
        [SerializeField] 
        protected float                 moveSpeed;
        [field :SerializeField] 
        public float                    JumpForce {get; protected set;}
        public Rigidbody2D              Rigid2D  {get; protected set;}
        public Vector2                  MoveDir  { get; protected set;}
        public NotifyValue<bool>        IsGrounded = new();
        public NotifyValue<Vector2>     IsMoved  = new();
        
        protected void Awake()
        {
            Rigid2D = GetComponent<Rigidbody2D>();
            
            _mainCamera = Camera.main;
        }

        protected void Start()
        {
            _minLimit = _mainCamera.ViewportToWorldPoint(new Vector2(0, 0));
            _maxLimit = _mainCamera.ViewportToWorldPoint(new Vector2(1, 1));
        }
        
        protected void FixedUpdate()
        {
            MovementHorizontal(MoveDir.x);
            CheckGround();
        }

        protected void LateUpdate()
        {
            Vector3 position = transform.position;
            position.x = Mathf.Clamp(position.x, _minLimit.x + offset, _maxLimit.x - offset);
            position.y = Mathf.Clamp(position.y, _minLimit.y + offset ,_maxLimit.y - offset);
            transform.position = position;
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
            if (!IsGrounded.Value) return;
            
            Rigid2D.AddForceY(jumpForce, ForceMode2D.Impulse);
        }
        
        public void SetMoveDir(Vector2 moveDir)
        {
            this.MoveDir = moveDir;
        }
    }
}