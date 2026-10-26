using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace sung_wook
{
    public class PlayerInputReader : MonoBehaviour
    {
        private Controls                            _controls;
        private float                               _jumpForce;
        public Vector2                              moveInput;

        public event Action<float, ForceMode2D>     OnJumpPressed;
        public event Action<bool>                   OnInteraction;
        public event Action                         OnDashPressed;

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
            if (context.performed)
            {
                OnJumpPressed?.Invoke(_jumpForce, ForceMode2D.Impulse);
            }
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            OnDashPressed?.Invoke();
        }

        public void SetJumpForce(float jumpForce)
        {
            this._jumpForce = jumpForce;
        }
    }   
}