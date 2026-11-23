using UnityEngine;

namespace sung_wook
{
    public class EnemyGarbage : AbstractAgent
    {
        [SerializeField]
        private float      detectionRadius;
        [SerializeField]
        private Transform  targetTrm;
        private Vector2    _direction;

        protected override void Update()
        {
            base.Update();

            FindTarget();

            Movement.SetMoveDir(new Vector2(Mathf.Sign(_direction.x),  _direction.y));

            Animation.SetAnimatorParameter(this);
            Renderer.FlipX(this);

            bool isMoved = Movement.MoveDir.x != 0 || Movement.MoveDir.y != 0;
            Effect.OnFootStepEffect(isMoved);
        }

        private void FindTarget()
        {
            if (targetTrm == null)
            {
                var player = FindFirstObjectByType<Player>();
                if (player == null)
                {
                    _direction = Vector2.zero;
                    return;
                }
                targetTrm = player.transform;
            }

            _direction = targetTrm.position - transform.position;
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
