using UnityEngine;

namespace sung_wook
{
    public abstract class AbstractAgentRenderer : MonoBehaviour
    {
        protected Transform _rootTrm;
        public bool IsFacingRight { get; protected set; }

        protected virtual void Awake()
        {
            _rootTrm = transform.root;
            IsFacingRight = _rootTrm.right.x >= 0f;
        }

        public virtual void FlipX(AbstractAgent agent, CameraFollowObject cameraFollowObject = null)
        {
            float signX = agent.Movement.MoveDir.x;

            if (Mathf.Approximately(signX, 0f)) return;

            bool facingRight = signX > 0f;

            if (IsFacingRight == facingRight) return;

            IsFacingRight = facingRight;

            if (cameraFollowObject != null)
            {
                cameraFollowObject.CallTurn();
            }
            else
            {
                _rootTrm.eulerAngles = new Vector3(0f, facingRight ? 0f : 180f, 0f);
            }
        }
    }
}