using UnityEngine;
using AnimatorHashDataSO = sung_wook.Utils.AnimatorHashDataSO;


namespace sung_wook
{
    public class PlayerAnimation : AbstractAgentAnimation
    {
        [SerializeField]
        private AnimatorHashDataSO  VELOCITY_X;
        [SerializeField]
        private AnimatorHashDataSO  VELOCITY_Y;
        [SerializeField]
        private AnimatorHashDataSO  BLINK;
        [SerializeField]
        private AnimatorHashDataSO  OPEN;
        [SerializeField]
        private AnimatorHashDataSO  CLOSE;
        [SerializeField]
        private AnimatorHashDataSO  DASH;
        [SerializeField]
        private AnimatorHashDataSO  DEAD;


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