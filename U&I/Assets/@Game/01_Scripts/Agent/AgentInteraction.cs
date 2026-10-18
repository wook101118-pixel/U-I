using UnityEngine;

namespace sung_wook
{
    public class AgentInteraction : MonoBehaviour
    {
        private float _tempTimer = 0;
        [SerializeField] 
        private float coolTime;
        private bool _isInteraction;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent(out IInteractableHold interactableHold))
            {
                interactableHold.OnEnableUI();
            }
        }

        private void OnTriggerStay2D(Collider2D collision)
        {
            if (collision.TryGetComponent(out IInteractableHold interactableHold) && _isInteraction)
            {
                _tempTimer += Time.deltaTime;

                if (_tempTimer >= coolTime)
                {
                    interactableHold.OnInteractHold();
                    _tempTimer = 0;
                }
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.TryGetComponent(out IInteractableHold interactableHold))
            {
                _tempTimer = 0;
                interactableHold.OnDisableUI();
            }
        }
        
        public void SetIsInteraction(bool isInteraction)
        {
            this._isInteraction = isInteraction;
        }
    }   
}
