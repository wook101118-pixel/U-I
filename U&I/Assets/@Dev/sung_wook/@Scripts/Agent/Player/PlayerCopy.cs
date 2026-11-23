using UnityEngine;

namespace sung_wook
{
    public class PlayerCopy : MonoBehaviour, ISkillAbility
    {
        [SerializeField] private PlayerClone clonePrefab;

        private Player      player;
        private PlayerClone clone;

        public SkillType Type              => SkillType.Copy;
        public float     CooldownRemaining => 0f;
        public float     CooldownDuration  => 0f;
        public int       Charges           => clone == null ? 1 : 0;
        public int       MaxCharges        => 1;

        public bool CanUse =>
            player.CanControl && clone == null && SkillFileBinding.IsEnabled(SkillType.Copy);

        private void Awake()
        {
            player = GetComponentInParent<Player>();
        }

        private void OnEnable()
        {
            SkillAbilities.Register(this);
        }

        private void OnDisable()
        {
            SkillAbilities.Unregister(this);
            RemoveClone();
        }

        private void Update()
        {
            if (!SkillFileBinding.IsEnabled(SkillType.Copy)) RemoveClone();
        }

        public bool TryUse()
        {
            if (!CanUse) return false;

            clone = Instantiate(clonePrefab, player.transform.position, player.transform.rotation);
            return true;
        }

        public void RemoveClone()
        {
            if (clone == null) return;

            Destroy(clone.gameObject);
            clone = null;
        }
    }
}
