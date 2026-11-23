using System;
using System.Collections;
using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(CanvasGroup))]
    public class HideDuringCutscene : MonoBehaviour
    {
        public static bool IsCutscene { get; private set; }

        private static event Action<bool> CutsceneChanged;

        public static void SetCutscene(bool cutscene)
        {
            if (IsCutscene == cutscene) return;

            IsCutscene = cutscene;
            CutsceneChanged?.Invoke(cutscene);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            IsCutscene      = false;
            CutsceneChanged = null;
        }

        [SerializeField] private float fadeOutTime = 0.3f;
        [SerializeField] private float fadeInTime  = 1;

        private CanvasGroup group;
        private Coroutine   fade;
        private bool        hidden;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            CutsceneChanged += Apply;

            if (IsCutscene)
            {
                hidden = true;
                SetVisible(0f);
            }
        }

        private void OnDisable()
        {
            CutsceneChanged -= Apply;
            StopFade();
            SetVisible(1f);
            hidden = false;
        }

        private void Apply(bool hide)
        {
            if (hide == hidden) return;
            hidden = hide;

            StopFade();

            group.interactable   = false;
            group.blocksRaycasts = false;

            fade = hide ? StartCoroutine(Fade(0f, fadeOutTime))
                        : StartCoroutine(Fade(1f, fadeInTime));
        }

        private IEnumerator Fade(float target, float time)
        {
            float start    = group.alpha;
            float duration = Mathf.Max(0.01f, time);

            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t / duration));
                yield return null;
            }

            SetVisible(target);
            fade = null;
        }

        private void StopFade()
        {
            if (fade != null) StopCoroutine(fade);
            fade = null;
        }

        private void SetVisible(float alpha)
        {
            group.alpha          = alpha;
            group.interactable   = alpha >= 1f;
            group.blocksRaycasts = alpha >= 1f;
        }
    }
}
