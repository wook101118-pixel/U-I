using UnityEngine;
using UnityEngine.UI;

namespace sung_wook
{
    public class NoticePulse : MonoBehaviour
    {
        [SerializeField] private Graphic graphic;
        [SerializeField] private float   period   = 1f;
        [SerializeField] private float   maxAlpha = 1f;

        public bool Visible { get; set; }

        private void Awake()
        {
            SetAlpha(0f);
        }

        private void Update()
        {
            float wave = 0.5f - 0.5f * Mathf.Cos(Time.unscaledTime * 2f * Mathf.PI / Mathf.Max(0.01f, period));
            SetAlpha(Visible ? wave * maxAlpha : 0f);
        }

        private void SetAlpha(float alpha)
        {
            if (graphic == null) return;

            Color color = graphic.color;
            if (Mathf.Approximately(color.a, alpha)) return;

            color.a = alpha;
            graphic.color = color;
        }
    }
}
