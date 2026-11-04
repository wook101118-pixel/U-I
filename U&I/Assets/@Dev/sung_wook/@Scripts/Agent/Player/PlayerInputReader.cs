using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace sung_wook
{
    public class PlayerInputReader : MonoBehaviour
    {
        public Vector2                              moveInput { get; private set; }
        
        public event Action                         OnJumpPressed; 
        public event Action                         OnJumpReleased; 
        public event Action<bool>                   OnInteraction;
        public event Action                         OnDashPressed;
        
        private void OnDisable()
        {
            moveInput = Vector2.zero;
            OnInteraction?.Invoke(false);
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.canceled ? Vector2.zero : context.ReadValue<Vector2>();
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
                OnJumpPressed?.Invoke();
            }
            
            if (context.canceled)
            {
                OnJumpReleased?.Invoke();
            }
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                Debug.Log("Sprint");
                OnDashPressed?.Invoke();
            }
        }
    }   
}
