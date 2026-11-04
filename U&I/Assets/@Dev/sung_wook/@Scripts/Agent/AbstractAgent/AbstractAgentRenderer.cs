using UnityEngine;

namespace sung_wook
{
    public abstract class AbstractAgentRenderer : MonoBehaviour
    {
        protected Transform _rootTrm;

        protected virtual void Awake()
        {
            _rootTrm = transform.root;
        }
        
        public virtual void FlipX(AbstractAgent agent)
        {
            float signX = agent.Movement.MoveDir.x;
            
            if (Mathf.Approximately(signX, 1))
            {
                _rootTrm.eulerAngles = new Vector3(0, 0, 0);
            }
            else if (Mathf.Approximately(signX, -1))
            {
                _rootTrm.eulerAngles = new Vector3(0, 180, 0);
            }
        }
    }
}