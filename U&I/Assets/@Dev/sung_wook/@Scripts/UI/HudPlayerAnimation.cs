using System;
using UnityEngine;
using AnimatorHashDataSO = sung_wook.Utils.AnimatorHashDataSO;

namespace sung_wook
{
    [RequireComponent(typeof(Animator))]
    public class HudPlayerAnimation : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public AnimatorHashDataSO parameter;
            public float              weight;
        }

        [SerializeField] private AnimatorHashDataSO selectState;
        [SerializeField] private Entry[]            entries = Array.Empty<Entry>();

        private Animator animator;
        private bool     requested;

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            requested = false;
        }

        private void Update()
        {
            if (selectState == null || animator.IsInTransition(0)) return;

            bool selecting = animator.GetCurrentAnimatorStateInfo(0).shortNameHash == selectState.HashValue;

            if (!selecting)
            {
                requested = false;
                return;
            }

            if (requested) return;

            AnimatorHashDataSO next = Pick();
            if (next == null) return;

            animator.SetTrigger(next.HashValue);
            requested = true;
        }

        private AnimatorHashDataSO Pick()
        {
            float total = 0f;

            foreach (var entry in entries)
            {
                if (entry.parameter != null && entry.weight > 0f) total += entry.weight;
            }

            float roll = UnityEngine.Random.value * total;
            AnimatorHashDataSO picked = null;

            foreach (var entry in entries)
            {
                if (entry.parameter == null || entry.weight <= 0f) continue;

                picked = entry.parameter;
                roll  -= entry.weight;

                if (roll <= 0f) break;
            }

            return picked;
        }
    }
}
