using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class ScrollbarFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup scrollbarGroup;
    [SerializeField] private float       fadeInTime  = 0.15f;
    [SerializeField] private float       fadeOutTime = 0.4f;
    [SerializeField] private float       hideDelay   = 0.8f;

    private ScrollRect    _scroll;
    private RectTransform _scrollbarRect;
    private float         _idle;
    private Vector2       _lastPosition;

    private void Awake()
    {
        _scroll = GetComponent<ScrollRect>();
        if (scrollbarGroup != null)
        {
            _scrollbarRect        = (RectTransform)scrollbarGroup.transform;
            scrollbarGroup.alpha  = 0f;
        }
    }

    private void OnEnable()
    {
        _idle = hideDelay;
        if (_scroll != null) _lastPosition = _scroll.normalizedPosition;
        if (scrollbarGroup != null) scrollbarGroup.alpha = 0f;
    }

    private void LateUpdate()
    {
        if (scrollbarGroup == null) return;

        Vector2 position = _scroll.normalizedPosition;
        bool scrolled    = (position - _lastPosition).sqrMagnitude > 0.000001f && CanScroll();
        _lastPosition    = position;

        if (scrolled || IsPointerOverScrollbar()) _idle = 0f;
        else                                      _idle += Time.unscaledDeltaTime;

        bool  show   = _idle < hideDelay && CanScroll();
        float target = show ? 1f : 0f;
        float time   = show ? fadeInTime : fadeOutTime;
        float step   = time > 0f ? Time.unscaledDeltaTime / time : 1f;

        scrollbarGroup.alpha = Mathf.MoveTowards(scrollbarGroup.alpha, target, step);
    }

    private bool CanScroll()
    {
        if (_scroll.content == null) return false;

        var viewport = _scroll.viewport != null ? _scroll.viewport : (RectTransform)_scroll.transform;
        return _scroll.content.rect.height > viewport.rect.height + 0.5f;
    }

    private bool IsPointerOverScrollbar()
    {
        if (_scrollbarRect == null || Mouse.current == null || !_scrollbarRect.gameObject.activeInHierarchy) return false;

        var canvas = _scrollbarRect.GetComponentInParent<Canvas>();
        var cam    = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        return RectTransformUtility.RectangleContainsScreenPoint(_scrollbarRect, Mouse.current.position.ReadValue(), cam);
    }
}
