using System;
using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class AgentMovement : MonoBehaviour
    {
        [SerializeField] 
        private float moveSpeed;
        
        [field :SerializeField]
        public float JumpForce {get; private set;}
        private Rigidbody2D _rigid;
        public Vector2 moveDir;

        private void Awake()
        {
            _rigid = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            MovementHorizontal(moveDir.x);
        }


        private void MovementHorizontal(float moveDirX)
        {
            _rigid.linearVelocityX = moveDirX * moveSpeed; 
        }

        public void Jump(float jumpForce, ForceMode2D mode = ForceMode2D.Impulse)
        {
            _rigid.AddForceY(jumpForce, ForceMode2D.Impulse);
        }
        
        public void SetMoveDir(Vector2 moveDir)
        {
            this.moveDir = moveDir;
        }
    }
}