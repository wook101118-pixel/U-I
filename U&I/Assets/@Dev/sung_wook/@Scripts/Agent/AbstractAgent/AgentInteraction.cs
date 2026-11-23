using UnityEngine;

namespace sung_wook
{
    public class AgentInteraction : MonoBehaviour
    {
        private bool isHolding;
        private float holdTimer;

        private IInteractableHold target;
        private Collider2D targetCollider;

        public bool HasInteractableTarget => targetCollider != null && target != null && target.CanInteract;

        private void Update()
        {
            if (target is IInteractableCharge charge && targetCollider != null)
            {
                charge.SetCharging(isHolding && target.CanInteract);
                holdTimer = 0f;
                return;
            }

            if (!isHolding ||targetCollider == null || !target.CanInteract)
            {
                holdTimer = 0f;
                return;
            }
            
            holdTimer += Time.deltaTime;

            if (holdTimer < target.HoldDuration)
                return;

            holdTimer = 0f;
            target.Interact();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out IInteractableHold interactable))
                return;

            Debug.Log(other.name);
            ReleaseCharge();
            target = interactable;
            targetCollider = other;
            holdTimer = 0f;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other != targetCollider)
                return;

            Debug.Log(other.name);
            ReleaseCharge();
            target = null;
            targetCollider = null;
            holdTimer = 0f;
        }

        private void ReleaseCharge()
        {
            if (target is IInteractableCharge charge && targetCollider != null)
            {
                charge.SetCharging(false);
            }
        }

        public void SetIsInteraction(bool held)
        {
            isHolding = held;
            
            if (!held)
                holdTimer = 0f;
        }

        private void OnDisable()
        {
            SetIsInteraction(false);
            ReleaseCharge();
            target = null;
            targetCollider = null;
        }
    }   
}
