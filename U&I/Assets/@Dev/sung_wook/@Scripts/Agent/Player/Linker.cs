using UnityEngine;

namespace sung_wook
{
    public class Linker : MonoBehaviour
    {
        [field: SerializeField] public bool HasLinker { get; private set; }
        public bool IsLinking { get; private set; }

        [SerializeField] private Transform playerTransform;
        [SerializeField] private Transform linkerTransform;

        private Player player;
        private PlayerAnimation playerAnimation;
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private bool hasMoved;
        private bool wasSimulated;
        private bool wasMovementEnabled;

        private void Awake()
        {
            player = playerTransform.GetComponent<Player>();
            playerAnimation = playerTransform.GetComponentInChildren<PlayerAnimation>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            animator = GetComponentInChildren<Animator>();

            spriteRenderer.enabled = false;
            animator.enabled = false;
        }

        public void InstallLinker()
        {
            if (IsLinking) return;

            HasLinker = true;
            linkerTransform.position = playerTransform.position;
            animator.enabled = true;
            spriteRenderer.enabled = true;
        }

        public void MoveToLinker()
        {
            if (!HasLinker || IsLinking || !player.CanControl) return;

            IsLinking = true;
            hasMoved = false;
            wasSimulated = player.Movement.Rigid2D.simulated;
            wasMovementEnabled = player.Movement.enabled;

            player.SetControlEnabled(false, true);
            player.Movement.enabled = false;
            player.Movement.Rigid2D.linearVelocity = Vector2.zero;
            player.Movement.Rigid2D.angularVelocity = 0f;
            player.Movement.Rigid2D.simulated = false;
            playerAnimation.StartLinker();
        }

        public void FinishStartLinker()
        {
            if (!IsLinking || hasMoved) return;

            hasMoved = true;
            playerTransform.position = linkerTransform.position;
            player.Dash.ResetDashState();
            player.Movement.ResetAfterTeleport();

            HasLinker = false;
            animator.enabled = false;
            spriteRenderer.enabled = false;
            playerAnimation.EndLinker();
        }

        public void FinishEndLinker()
        {
            if (!IsLinking || !hasMoved) return;
            RestorePlayer();
        }

        public void CancelMove()
        {
            if (!IsLinking || player == null) return;

            playerAnimation.CancelLinker();
            RestorePlayer();
        }

        private void RestorePlayer()
        {
            player.Movement.Rigid2D.simulated = wasSimulated;
            player.Movement.enabled = wasMovementEnabled;
            player.SetControlEnabled(true);

            IsLinking = false;
            hasMoved = false;
        }

        private void OnDisable()
        {
            CancelMove();
        }
    }
}