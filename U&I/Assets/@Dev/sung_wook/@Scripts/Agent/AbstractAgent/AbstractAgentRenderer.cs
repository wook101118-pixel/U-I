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
        }
        
        public virtual void FlipX(AbstractAgent agent, CameraFollowObject cameraFollowObject = null)
        {
            float signX = agent.Movement.MoveDir.x;
            
            if (Mathf.Approximately(signX, 1))
            {
                IsFacingRight = true;
                
                if (cameraFollowObject != null)
                {
                    cameraFollowObject.CallTurn();
                }
                else
                {
                    _rootTrm.eulerAngles = new Vector3(0, 0, 0);   
                }
            }
            else if (Mathf.Approximately(signX, -1))
            {
                IsFacingRight = false;

                if (cameraFollowObject != null)
                {
                    cameraFollowObject.CallTurn();   
                }
                else
                {
                    _rootTrm.eulerAngles = new Vector3(0, 180, 0);
                }
            }
        }
    }
}