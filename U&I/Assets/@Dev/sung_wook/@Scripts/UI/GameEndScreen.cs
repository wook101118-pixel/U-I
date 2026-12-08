using System;
using sung_wook.Scene;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace sung_wook
{
    [RequireComponent(typeof(CanvasGroup))]
    public class GameEndScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text    timeText;
        [SerializeField] private CanvasGroup prompt;
        [SerializeField] private string      timeFormat  = "걸린 시간  {0}";
        [SerializeField] private float       fadeTime    = 1f;
        [SerializeField] private float       inputDelay  = 1.5f;
        [SerializeField] private float       blinkPeriod = 1.2f;

        private CanvasGroup group;
        private float       shownTime;
        private bool        shown;
        private bool        leaving;

        private void Awake()
        {
            group                    = GetComponent<CanvasGroup>();
            group.ignoreParentGroups = true;
            SetVisible(0f, false);
            if (prompt != null) prompt.alpha = 0f;
        }

        public void Show(float playTime)
        {
            if (shown) return;

            shown     = true;
            shownTime = Time.unscaledTime;

            if (timeText != null) timeText.text = string.Format(timeFormat, FormatTime(playTime));
            SetVisible(0f, true);
        }

        private void Update()
        {
            if (!shown) return;

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) SoundUIManager.UseEscape();

            float elapsed = Time.unscaledTime - shownTime;
            bool  ready   = elapsed >= inputDelay;

            group.alpha = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, fadeTime));

            if (prompt != null)
            {
                float wave = 0.5f - 0.5f * Mathf.Cos((elapsed - inputDelay) * 2f * Mathf.PI / Mathf.Max(0.01f, blinkPeriod));
                prompt.alpha = ready ? 0.35f + 0.65f * wave : 0f;
            }

            if (!ready || leaving || !AnyKeyPressed(keyboard)) return;

            leaving = true;
            GoToTitle();
        }

        private static bool AnyKeyPressed(Keyboard keyboard)
        {
            if (keyboard == null || !keyboard.anyKey.wasPressedThisFrame) return false;

            foreach (var key in keyboard.allKeys)
            {
                if (key != null && key.keyCode != Key.Escape && key.wasPressedThisFrame) return true;
            }

            return false;
        }

        private static void GoToTitle()
        {
            if (SceneLoadManager.HasInstance) SceneLoadManager.Instance.LoadScene(Define.SceneNames.Intro);
            else                              SceneManager.LoadScene(Define.SceneNames.Intro.ToString());
        }

        private void SetVisible(float alpha, bool blocking)
        {
            group.alpha          = alpha;
            group.interactable   = false;
            group.blocksRaycasts = blocking;
        }

        private static string FormatTime(float seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(Mathf.Max(0f, seconds));

            return time.TotalHours >= 1d
                ? $"{(int)time.TotalHours}:{time.Minutes:00}:{time.Seconds:00}"
                : $"{time.Minutes:00}:{time.Seconds:00}";
        }
    }
}
