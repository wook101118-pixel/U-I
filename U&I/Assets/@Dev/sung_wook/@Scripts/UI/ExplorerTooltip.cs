using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace sung_wook
{
    public class ExplorerTooltip : MonoBehaviour
    {
        [SerializeField] private RectTransform panel;
        [SerializeField] private TMP_Text      label;
        [SerializeField] private Vector2       padding     = new(12f, 8f);
        [SerializeField] private Vector2       cursorOffset = new(20f, -20f);
        [SerializeField] private float         maxWidth    = 520f;
        [SerializeField] private float         showDelay   = 0.35f;

        public static ExplorerTooltip Instance { get; private set; }

        private RectTransform _area;
        private string        _pending;
        private float         _delay;
        private bool          _visible;
        private bool          _hovered;
        private float         _hideAt;

        private void Awake()
        {
            Instance = this;
            _area    = (RectTransform)transform;
            if (panel != null) panel.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public static void Show(string text)
        {
            if (Instance != null) Instance.Request(text);
        }

        public static void Hide()
        {
            if (Instance != null) Instance.HideNow();
        }

        public static void Notify(string text, float seconds = 2.5f)
        {
            if (Instance == null || string.IsNullOrEmpty(text)) return;

            Instance._pending = text;
            Instance._visible = true;
            Instance._hovered = false;
            Instance._hideAt  = Time.unscaledTime + Mathf.Max(0.1f, seconds);
            if (Instance.panel != null) Instance.panel.gameObject.SetActive(true);
            Instance.ApplyText();
        }

        private void Request(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                HideNow();
                return;
            }

            _pending = text;
            _hideAt  = 0f;
            if (_visible) ApplyText();
            else          _delay = showDelay;
        }

        private void HideNow()
        {
            if (_visible && _hovered) SoundManager.Instance.PlaySFX((int)SfxId.TooltipHide);

            _hideAt  = 0f;
            _pending = null;
            _visible = false;
            _hovered = false;
            if (panel != null) panel.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (_pending == null || panel == null || label == null) return;

            if (_hideAt > 0f && Time.unscaledTime >= _hideAt)
            {
                HideNow();
                return;
            }

            if (!_visible)
            {
                _delay -= Time.unscaledDeltaTime;
                if (_delay > 0f) return;

                _visible = true;
                _hovered = true;
                panel.gameObject.SetActive(true);
                ApplyText();
                SoundManager.Instance.PlaySFX((int)SfxId.TooltipShow);
            }

            Resize();
            FollowPointer();
        }

        private void ApplyText()
        {
            label.text = _pending;
        }

        private void Resize()
        {
            Vector2 size = label.GetPreferredValues(_pending, maxWidth, 0f);
            size.x = Mathf.Min(size.x, maxWidth);

            label.rectTransform.sizeDelta = size;
            panel.sizeDelta = size + padding * 2f;
        }

        private void FollowPointer()
        {
            if (Mouse.current == null) return;

            Vector2 screen = Mouse.current.position.ReadValue();
            var canvas     = _area.GetComponentInParent<Canvas>();
            var cam        = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_area, screen, cam, out Vector2 local)) return;

            Vector2 pos  = local + cursorOffset;
            Rect    area = _area.rect;
            Vector2 size = panel.sizeDelta;

            if (pos.x + size.x > area.xMax) pos.x = local.x - cursorOffset.x - size.x;
            if (pos.y - size.y < area.yMin) pos.y = local.y - cursorOffset.y + size.y;

            pos.x = Mathf.Clamp(pos.x, area.xMin, area.xMax - size.x);
            pos.y = Mathf.Clamp(pos.y, area.yMin + size.y, area.yMax);

            panel.anchoredPosition = new Vector2(Mathf.Round(pos.x), Mathf.Round(pos.y));
        }
    }
}
