
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace sung_wook
{
    public class AgentInputReader : MonoBehaviour, Controls.IPlayerActions
    {
        private Controls _controls;
        private float jumpForce;
        public Vector2 MoveInput;

        public event Action<float, ForceMode2D> OnJumpPressed;
        public event Action<bool> OnInteraction;
        public event Action OnDashPressed;

        private void Awake()
        {
            _controls = new Controls();
            _controls.Player.SetCallbacks(this);
        }

        private void OnEnable()
        {
            _controls.Enable();
        }

        private void OnDisable()
        {
            _controls.Disable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MoveInput = context.ReadValue<Vector2>();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if (context.started || context.performed)
                OnInteraction?.Invoke(true);
            else if  (context.canceled)
                OnInteraction?.Invoke(false);
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnJumpPressed?.Invoke(jumpForce, ForceMode2D.Impulse);
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            OnDashPressed?.Invoke();
        }

        public void SetJumpForce(float jumpForce)
        {
            this.jumpForce = jumpForce;
        }
    }   
}