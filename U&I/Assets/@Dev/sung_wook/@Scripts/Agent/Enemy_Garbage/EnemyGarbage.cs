using UnityEngine;

namespace sung_wook
{
    public class EnemyGarbage : AbstractAgent
    {
        [SerializeField]
        private float      detectionRadius;
        [SerializeField]
        private bool       findTarget;
        [SerializeField]
        private Transform  targetTrm;
        private Vector2    _direction;
        
        
        protected override void Awake()
        {
            base.Awake();
            
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }

        protected override void Start()
        {
            base.Start();
        }

        protected override void Update()
        {
            base.Update();

            FindTarget();
            
            //if (findTarget)
            //{
                Movement.SetMoveDir(new Vector2(Mathf.Sign(_direction.x),  _direction.y));
            //}
            //else
            //{
                //Movement.SetMoveDir(Vector2.zero);
            //}
            
            Animation.SetAnimatorParameter(this);
            Renderer.FlipX(this);
            
            bool isMoved = Movement.MoveDir.x != 0 || Movement.MoveDir.y != 0;
            Effect.OnFootStepEffect(isMoved);
        }

        private void FindTarget()
        {
            _direction = targetTrm.position - transform.position;
            //findTarget = _direction.magnitude < detectionRadius;
        }
        
    #if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.greenYellow;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
    #endif
    }
}