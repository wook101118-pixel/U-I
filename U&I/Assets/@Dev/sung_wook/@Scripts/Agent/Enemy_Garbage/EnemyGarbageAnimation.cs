using sung_wook.Utils;
using UnityEngine;

namespace sung_wook
{
    public class EnemyGarbageAnimation : AbstractAgentAnimation
    {
        [SerializeField]
        private AnimatorHashDataSO  VELOCITY_X;
        [SerializeField]
        private AnimatorHashDataSO  VELOCITY_Y;
        [SerializeField]
        private AnimatorHashDataSO  BLINK;
        [SerializeField]
        private AnimatorHashDataSO  ATTACK;


        public override void SetAnimatorParameter(AbstractAgent agent)
        {
            base.SetAnimatorParameter(agent);
            
            SetFloat(VELOCITY_X.HashValue, Mathf.Abs(agent.Movement.MoveDir.x));
            SetFloat(VELOCITY_Y.HashValue, agent.Movement.Rigid2D.linearVelocity.y);
            
        }
        
        public override void SetBlink()
        {
            base.SetBlink();
            
            bool isBlink = UnityEngine.Random.Range(0, 2) == 1 ? true : false; 
            SetBoolean(BLINK.HashValue, isBlink);
        }
    }
}