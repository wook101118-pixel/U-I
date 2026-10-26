using UnityEngine;

namespace sung_wook
{
    public abstract class AbstractAgent : MonoBehaviour
    {
        public AbstractAgentAnimation           Animation   {get; protected set;}
        public AbstractAgentEffect              Effect      {get; protected set;}
        public AbstractAgentMovement            Movement    {get; protected set;}
        public AbstractAgentRenderer            Renderer    {get; protected set;}

        protected virtual void Awake()
        {
            Movement   = GetComponent<AbstractAgentMovement>();
            Animation  = GetComponentInChildren<AbstractAgentAnimation>();
            Effect     = GetComponentInChildren<AbstractAgentEffect>();
            Renderer   = GetComponentInChildren<AbstractAgentRenderer>();
        }

        protected virtual void OnEnable()
        {
            
        }

        protected virtual void Start()
        {
            
        }

        protected virtual void Update()
        {
            
        }
    }   
}