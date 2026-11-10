using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace sung_wook
{
    public class PlayerInputReader : MonoBehaviour
    {
        public Vector2                              moveInput      { get; private set; }
        
        public event Action                         OnJumpKeyPressed; 
        public event Action                         OnJumpKeyReleased; 
        public event Action<bool>                   OnInteractionKeyPressed;
        public event Action                         OnDashKeyPressed;
        public event Action                         OnLinkerKeyPressed;
        
        private void OnDisable()
        {
            moveInput = Vector2.zero;
            OnInteractionKeyPressed?.Invoke(false);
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
                OnInteractionKeyPressed?.Invoke(true);
            }
            else if  (context.canceled)
            {
                OnInteractionKeyPressed?.Invoke(false);
            }
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                OnJumpKeyPressed?.Invoke();
            }
            
            if (context.canceled)
            {
                OnJumpKeyReleased?.Invoke();
            }
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                Debug.Log("Sprint");
                OnDashKeyPressed?.Invoke();
            }
        }

        public void OnLinker(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                Debug.Log("Linker");
                OnLinkerKeyPressed?.Invoke();
            }
        }
    }   
}
