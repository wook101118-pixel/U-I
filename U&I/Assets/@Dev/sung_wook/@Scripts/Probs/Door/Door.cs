using System;
using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(Animator))]
    public class Door : MonoBehaviour, IInteractableHold
    {
        [SerializeField] private float holdDuration = 0.5f;
        [SerializeField] private Collider2D blocker;

        private Animator animator;
        private bool isOpen;

        public bool CanInteract => isActiveAndEnabled && !isOpen;
        public float HoldDuration => holdDuration;

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void Interact()
        {
            if (!CanInteract)
                return;

            Debug.Log("OpenDOOR");
            isOpen = true;

            if (blocker != null)
            {
                blocker.enabled = false;
            }

            animator.SetTrigger("DoorOpen");
            Debug.Log("문이 열렸습니다.");
        }
    }
}