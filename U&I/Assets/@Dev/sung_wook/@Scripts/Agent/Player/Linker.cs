using UnityEngine;

namespace sung_wook
{
    public class Linker : MonoBehaviour, ISkillAbility
    {
        [field: SerializeField]
        public bool                             HasLinker { get; private set; }
        public bool                             IsLinking { get; private set; }

        [SerializeField] private Transform      playerTransform;
        [SerializeField] private Transform      linkerTransform;

        [Header("Install Rules")]
        [SerializeField] private LayerMask      groundLayers        = GameLayers.GroundMask;
        [SerializeField] private float          groundCheckDistance = 0.3f;

        public bool                             IsMarkSuspended { get; private set; }

        private Player                         player;

        public SkillType Type              => SkillType.Linker;
        public float     CooldownRemaining => 0f;
        public float     CooldownDuration  => 0f;
        public int       Charges           => -1;
        public int       MaxCharges        => -1;

        public bool CanUse =>
            player != null && player.CanControl && !IsLinking && SkillFileBinding.IsEnabled(SkillType.Linker) &&
            (HasLinker ? !IsMarkSuspended : player.Movement.IsGrounded.Value);

        public bool TryUse()
        {
            return player != null && player.UseLinker();
        }

        private void OnEnable()
        {
            SkillAbilities.Register(this);
        }
        private PlayerAnimation                 playerAnimation;
        private SpriteRenderer                  spriteRenderer;
        private Animator                        animator;
        private bool                            hasMoved;
        private bool                            wasSimulated;
        private bool                            wasMovementEnabled;

        private void Awake()
        {
            player          = playerTransform.GetComponent<Player>();
            playerAnimation = playerTransform.GetComponentInChildren<PlayerAnimation>();
            spriteRenderer  = GetComponentInChildren<SpriteRenderer>();
            animator        = GetComponentInChildren<Animator>();

            spriteRenderer.enabled = false;
            animator.enabled       = false;
        }

        public void InstallLinker()
        {
            if (IsLinking) return;

            if (!player.Movement.IsGrounded.Value) return;

            Vector3 feet   = playerTransform.position;
            Vector3 up     = player.Movement.UpDirection;
            Vector3 center = feet + up * 0.5f;
            if (NoLinkZone.Contains(feet, out var zone) || NoLinkZone.Contains(center, out zone))
            {
                zone.FlashRefused();
                return;
            }

            AnchorPlatform.DetachMark(this);

            HasLinker = true;
            IsMarkSuspended = false;
            SoundManager.Instance.PlaySFX((int)SfxId.LinkerInstall);
            linkerTransform.position = feet;
            animator.enabled = true;
            spriteRenderer.enabled = true;

            var anchor = FindGroundAnchor(feet);
            if (anchor != null) anchor.AttachMark(this, feet);
        }

        private void Update()
        {
            if (HasLinker && !IsLinking && !SkillFileBinding.IsEnabled(SkillType.Linker)) ClearMark();
        }

        public void ClearMark()
        {
            if (IsLinking) return;

            HideMark();
        }

        private void HideMark()
        {
            HasLinker       = false;
            IsMarkSuspended = false;
            AnchorPlatform.DetachMark(this);
            animator.enabled       = false;
            spriteRenderer.enabled = false;
        }

        public void SetMarkPosition(Vector3 position)
        {
            linkerTransform.position = position;
        }

        public void SetMarkSuspended(bool suspended)
        {
            IsMarkSuspended = suspended;

            bool visible = HasLinker && !suspended;
            animator.enabled = visible;
            spriteRenderer.enabled = visible;
        }

        private AnchorPlatform FindGroundAnchor(Vector3 feet)
        {
            Vector2 up = player != null ? player.Movement.UpDirection : Vector2.up;
            var hit = Physics2D.Raycast((Vector2)feet + up * 0.1f, -up, groundCheckDistance, groundLayers);
            return hit.collider != null ? hit.collider.GetComponentInParent<AnchorPlatform>() : null;
        }

        public void MoveToLinker()
        {
            if (!HasLinker || IsLinking || IsMarkSuspended || !player.CanControl) return;

            IsLinking = true;
            hasMoved = false;
            SoundManager.Instance.PlaySFX((int)SfxId.LinkerMove);
            wasSimulated = player.Movement.Rigid2D.simulated;
            wasMovementEnabled = player.Movement.enabled;

            player.SetControlEnabled(false, true);
            if (player.InputReader != null) player.InputReader.SetMoveLocked(true);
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

            HideMark();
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
            if (player.InputReader != null) player.InputReader.SetMoveLocked(false);
            player.SetControlEnabled(true);

            IsLinking = false;
            hasMoved = false;
        }

        private void OnDisable()
        {
            SkillAbilities.Unregister(this);
            CancelMove();
        }
    }
}