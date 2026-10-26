using System;
using UnityEngine;

namespace sung_wook
{
    public class Door : MonoBehaviour, IInteractableHold
    {
        private static readonly int DoorOpen = Animator.StringToHash("DoorOpen");
        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public void OnEnableUI()
        {
            Debug.Log("Enter");
        }

        public void OnInteractHold()
        {
            Debug.Log("OnInteractHold");
            _animator.SetTrigger(DoorOpen);
        }

        public void OnDisableUI()
        {
            Debug.Log("Exit");
        }
    }
}