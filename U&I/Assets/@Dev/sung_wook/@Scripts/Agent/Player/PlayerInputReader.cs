using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace sung_wook
{
    public class PlayerInputReader : MonoBehaviour
    {
        public Vector2                              moveInput      { get; private set; }
        public bool                                 IsMoveLocked   { get; private set; }

        private Vector2                             heldMoveInput;

        public void SetMoveLocked(bool locked)
        {
            IsMoveLocked = locked;
            moveInput    = locked ? Vector2.zero : heldMoveInput;
        }

        public event Action                         OnJumpKeyPressed;
        public event Action                         OnJumpKeyReleased;
        public event Action<bool>                   OnInteractionKeyPressed;
        public event Action                         OnDashKeyPressed;
        public event Action                         OnLinkerKeyPressed;
        public event Action                         OnExplorerKeyPressed;
        public event Action                         OnGravityKeyPressed;
        public event Action                         OnCopyKeyPressed;
        public event Action                         OnCopyClearKeyPressed;

        private void OnDisable()
        {
            moveInput     = Vector2.zero;
            heldMoveInput = Vector2.zero;
            OnInteractionKeyPressed?.Invoke(false);
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            heldMoveInput = context.canceled ? Vector2.zero : context.ReadValue<Vector2>();
            moveInput     = IsMoveLocked ? Vector2.zero : heldMoveInput;
        }

        public void OnAttack(InputAction.CallbackContext context)
        {

        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if (context.started || context.performed) OnInteractionKeyPressed?.Invoke(true);
            else if (context.canceled)                OnInteractionKeyPressed?.Invoke(false);
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.started)  OnJumpKeyPressed?.Invoke();
            if (context.canceled) OnJumpKeyReleased?.Invoke();
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            if (context.started) OnDashKeyPressed?.Invoke();
        }

        public void OnLinker(InputAction.CallbackContext context)
        {
            if (context.started) OnLinkerKeyPressed?.Invoke();
        }

        public void OnExplorer(InputAction.CallbackContext context)
        {
            if (context.started) OnExplorerKeyPressed?.Invoke();
        }

        public void OnGravity(InputAction.CallbackContext context)
        {
            if (context.started) OnGravityKeyPressed?.Invoke();
        }

        public void OnCopy(InputAction.CallbackContext context)
        {
            if (context.started) OnCopyKeyPressed?.Invoke();
        }

        public void OnCopyClear(InputAction.CallbackContext context)
        {
            if (context.started) OnCopyClearKeyPressed?.Invoke();
        }
    }
}
