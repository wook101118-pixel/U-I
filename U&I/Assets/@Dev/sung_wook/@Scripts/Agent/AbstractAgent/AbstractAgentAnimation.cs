using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(Animator))]
    public abstract class AbstractAgentAnimation : MonoBehaviour
    {
        protected Animator            _animator;

        protected virtual void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
        }

        public virtual void SetAnimatorParameter(AbstractAgent agent)
        {
            
        }

        public virtual void SetBlink()
        {
            
        }
        
        public void SetBoolean(int animHash, bool value)  => _animator.SetBool(animHash, value);
        public void SetInteger(int animHash, int value)   => _animator.SetInteger(animHash, value);
        public void SetFloat(int animHash, float value)   => _animator.SetFloat(animHash, value);
        public void SetTrigger(int animHash)              => _animator.SetTrigger(animHash);
    }
}