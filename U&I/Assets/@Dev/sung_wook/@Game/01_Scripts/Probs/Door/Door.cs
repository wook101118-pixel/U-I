using UnityEngine;

namespace sung_wook
{
    public class Door : MonoBehaviour, IInteractableHold
    {
        public void OnEnableUI()
        {
            Debug.Log("Enter");
        }

        public void OnInteractHold()
        {
            Debug.Log("OnInteractHold");
        }

        public void OnDisableUI()
        {
            Debug.Log("Exit");
        }
    }
}