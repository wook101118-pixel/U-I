using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace sung_wook
{
    public class PlayerInputKeyView : MonoBehaviour
    {
        private enum Usage { Always, Restart, Move, Dash, Linker, Gravity, Explorer, Copy, CopyClear }

        [SerializeField] private Key       key;
        [SerializeField] private Usage     usage;
        [SerializeField] private Graphic[] graphics = System.Array.Empty<Graphic>();
        [SerializeField] private Image     holdFill;
        [SerializeField] private NoticePulse pickupNotice;
        [SerializeField] private float     dimBrightness = 0.55f;

        private Player          player;
        private StageController stage;
        private FileExplorerToggle explorer;
        private FileSystemState fileState;
        private Color[]         baseColors;
        private bool            dimmed;

        private void Awake()
        {
            baseColors = new Color[graphics.Length];

            for (int i = 0; i < graphics.Length; i++)
            {
                baseColors[i] = graphics[i] != null ? graphics[i].color : Color.white;
            }

            if (holdFill != null) holdFill.fillAmount = 0f;
        }

        private void Start()
        {
            player = FindFirstObjectByType<Player>();
            stage  = FindFirstObjectByType<StageController>();
            explorer  = FindFirstObjectByType<FileExplorerToggle>();
            fileState = FindFirstObjectByType<FileSystemState>();
        }

        private void Update()
        {
            bool pressed = key != Key.None && Keyboard.current != null && Keyboard.current[key].isPressed;

            SetDimmed(pressed || !IsUsable());

            if (holdFill != null) holdFill.fillAmount = stage != null ? stage.RestartProgress : 0f;
            if (pickupNotice != null) pickupNotice.Visible = fileState != null && fileState.PickupNotice;
        }

        private bool IsUsable()
        {
            switch (usage)
            {
                case Usage.Restart: return stage != null && stage.CanRestart;
                case Usage.Move:    return player != null && player.CanControl;
                case Usage.Dash:    return CanUse(SkillType.Dash);
                case Usage.Linker:  return CanUse(SkillType.Linker);
                case Usage.Gravity: return CanUse(SkillType.Gravity);
                case Usage.Explorer: return explorer != null && (explorer.IsOpen || (!explorer.IsBlocked && player != null && player.CanControl));
                case Usage.Copy:    return CanUse(SkillType.Copy);
                case Usage.CopyClear: return player != null && player.CanControl && player.Copy != null && player.Copy.HasClone;
                default:            return true;
            }
        }

        private static bool CanUse(SkillType type)
        {
            return SkillAbilities.TryGet(type, out var ability) && ability.CanUse;
        }

        private void SetDimmed(bool value)
        {
            if (value == dimmed) return;

            dimmed = value;

            for (int i = 0; i < graphics.Length; i++)
            {
                if (graphics[i] == null) continue;

                Color color = baseColors[i];

                if (value)
                {
                    color.r *= dimBrightness;
                    color.g *= dimBrightness;
                    color.b *= dimBrightness;
                }

                graphics[i].color = color;
            }
        }
    }
}
