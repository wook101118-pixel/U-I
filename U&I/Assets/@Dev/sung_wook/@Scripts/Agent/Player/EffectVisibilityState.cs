using UnityEngine;

namespace sung_wook
{
    public class EffectVisibilityState : StateMachineBehaviour
    {
        [SerializeField] private bool visible;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            animator.GetComponent<SpriteRenderer>().enabled = visible;
        }
    }
}