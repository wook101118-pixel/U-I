using UnityEngine;
using AnimatorHashDataSO = sung_wook.Utils.AnimatorHashDataSO;

namespace sung_wook
{
    public class PlayerAnimation : AbstractAgentAnimation
    {
        [SerializeField] private AnimatorHashDataSO VELOCITY_X;
        [SerializeField] private AnimatorHashDataSO VELOCITY_Y;
        [SerializeField] private AnimatorHashDataSO BLINK;
        [SerializeField] private AnimatorHashDataSO OPEN;
        [SerializeField] private AnimatorHashDataSO CLOSE;
        [SerializeField] private AnimatorHashDataSO DASH;
        [SerializeField] private AnimatorHashDataSO DEAD;
        [SerializeField] private AnimatorHashDataSO STARTLINKER;
        [SerializeField] private AnimatorHashDataSO ENDLINKER;

        private Player player;

        protected override void Awake()
        {
            base.Awake();
            player = GetComponentInParent<Player>();
        }

        public override void SetAnimatorParameter(AbstractAgent agent)
        {
            base.SetAnimatorParameter(agent);
            SetFloat(VELOCITY_X.HashValue, Mathf.Abs(agent.Movement.MoveDir.x));
            SetFloat(VELOCITY_Y.HashValue, agent.Movement.Rigid2D.linearVelocity.y);
        }

        public override void SetBlink()
        {
            base.SetBlink();
            bool isBlink = Random.Range(0, 2) == 1;
            SetBoolean(BLINK.HashValue, isBlink);
        }

        public void StartLinker()
        {
            SetFloat(VELOCITY_X.HashValue, 0f);
            SetFloat(VELOCITY_Y.HashValue, 0f);
            _animator.ResetTrigger(ENDLINKER.HashValue);
            SetTrigger(STARTLINKER.HashValue);
        }

        public void EndLinker()
        {
            SetTrigger(ENDLINKER.HashValue);
        }

        public void OnStartLinkerFinished()
        {
            player.Linker.FinishStartLinker();
        }

        public void OnEndLinkerFinished()
        {
            player.Linker.FinishEndLinker();
        }

        public void CancelLinker()
        {
            _animator.ResetTrigger(STARTLINKER.HashValue);
            _animator.ResetTrigger(ENDLINKER.HashValue);
            if (_animator.isActiveAndEnabled) _animator.Play("Base Layer.Idle", 0, 0f);
        }
    }
}