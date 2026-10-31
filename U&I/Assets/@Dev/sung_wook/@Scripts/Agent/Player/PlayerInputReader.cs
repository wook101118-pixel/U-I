using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace sung_wook
{
    public class PlayerInputReader : MonoBehaviour
    {
        private Player                              _player;
        private Controls                            _controls;
        private float                               _jumpForce;
        public Vector2                              moveInput;

        private float                               _coyoteTime      = 0.12f; // 원래: private float _coyoteTime = 2f;
        private float                               _coyoteTimeCounter;
        private float                               _jumpBufferTime  = 0.2f;
        private float                               _jumpBufferTimeCounter;
        private bool _jumpConsumed; // 추가: 원래 코드 없음 — 점프 성공 후 재착지 전까지 재사용 차단
        private bool _wasGrounded; // 추가: 원래 코드 없음 — 공중에서 지상으로 바뀌는 시점 감지

        public event Func<float, ForceMode2D, bool, bool> OnJumpPressed; // 원래: public event Func<float, ForceMode2D, bool> OnJumpPressed; — 세 번째 인자는 코요테 점프 허용 여부
        public event Action                         OnJumpReleased; 
        public event Action<bool>                   OnInteraction;
        public event Action                         OnDashPressed;

        private void Awake()
        {
            _player = GetComponent<Player>();
        }
        
        private void Update()
        {
            CoyoteTimeAndBuffer();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if (context.started || context.performed)
            {
                OnInteraction?.Invoke(true);
            }
            else if  (context.canceled)
            {
                OnInteraction?.Invoke(false);
            }
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                _jumpBufferTimeCounter = _jumpBufferTime;
            }
            
            if (context.canceled)
            {
                if (_player.Movement.Rigid2D.linearVelocityY > 0)
                {
                    OnJumpReleased?.Invoke(); 
                }
            }
        }
        
        private void CoyoteTimeAndBuffer()
        {
            bool grounded = _player.Movement.IsGrounded.Value; 
            if (grounded && !_wasGrounded) 
            {
                _jumpConsumed = false; 
            }
            _wasGrounded = grounded; 

            if (grounded && !_jumpConsumed) 
            {
                _coyoteTimeCounter = _coyoteTime;
            }
            else
            {
                _coyoteTimeCounter = Mathf.Max(0f, _coyoteTimeCounter - Time.deltaTime);
            }
            
            if (_jumpBufferTimeCounter > 0)
            {
                _jumpBufferTimeCounter = Mathf.Max(0f, _jumpBufferTimeCounter - Time.deltaTime); // 원래: _jumpBufferTimeCounter -= Time.deltaTime;
            }
            
            if (!_jumpConsumed && _coyoteTimeCounter > 0f && _jumpBufferTimeCounter > 0f) // 원래: if (_coyoteTimeCounter > 0f && _jumpBufferTimeCounter > 0f)
            {
                ExecuteJump();
            }
        }

        private void ExecuteJump()
        {
            bool jumped =
                OnJumpPressed?.Invoke(_player.Movement.JumpForce, ForceMode2D.Impulse, _coyoteTimeCounter > 0f) ?? false; // 원래: OnJumpPressed?.Invoke(_jumpForce, ForceMode2D.Impulse) ?? false; — 초기 프레임에도 실제 점프 힘 사용

            if (!jumped)
            {
                return;
            }

            _jumpBufferTimeCounter = 0f;
            _coyoteTimeCounter = 0f;
            _jumpConsumed = true; // 추가: 원래 코드 없음 — 접지 판정이 잠깐 남아도 중복 점프 방지
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                Debug.Log("Sprint");
                OnDashPressed?.Invoke();
            }
        }

        public void SetJumpForce(float jumpForce)
        {
            this._jumpForce = jumpForce;
        }
    }   
}
