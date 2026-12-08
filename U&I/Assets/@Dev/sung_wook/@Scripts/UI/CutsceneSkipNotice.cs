using UnityEngine;
using UnityEngine.InputSystem;

namespace sung_wook
{
    [RequireComponent(typeof(CanvasGroup))]
    public class CutsceneSkipNotice : MonoBehaviour
    {
        [SerializeField] private float showTime    = 2f;
        [SerializeField] private float fadeInTime  = 0.2f;
        [SerializeField] private float fadeOutTime = 0.6f;

        private CanvasGroup group;
        private float       remaining;

        private void Awake()
        {
            group                    = GetComponent<CanvasGroup>();
            group.ignoreParentGroups = true;
            group.interactable       = false;
            group.blocksRaycasts     = false;
            group.alpha              = 0f;
        }

        private void OnEnable()
        {
            CutsceneSkip.Started += HandleStarted;
            CutsceneSkip.Ended   += HandleEnded;
        }

        private void OnDisable()
        {
            CutsceneSkip.Started -= HandleStarted;
            CutsceneSkip.Ended   -= HandleEnded;

            remaining   = 0f;
            group.alpha = 0f;
        }

        private void Update()
        {
            if (CutsceneSkip.IsPlaying && !SoundUIManager.IsPaused && AnyKeyPressed()) Show();

            float target   = remaining > 0f ? 1f : 0f;
            float fadeTime = target > group.alpha ? fadeInTime : fadeOutTime;

            group.alpha = Mathf.MoveTowards(group.alpha, target, Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeTime));
            remaining   = Mathf.Max(0f, remaining - Time.unscaledDeltaTime);
        }

        private void HandleStarted(bool seen)
        {
            if (seen) Show();
        }

        private void HandleEnded()
        {
            remaining = 0f;
        }

        private void Show()
        {
            remaining = showTime;
        }

        private static bool AnyKeyPressed()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.anyKey.wasPressedThisFrame) return false;

            foreach (var key in keyboard.allKeys)
            {
                if (key != null && key.keyCode != Key.Escape && key.wasPressedThisFrame) return true;
            }

            return false;
        }
    }
}
