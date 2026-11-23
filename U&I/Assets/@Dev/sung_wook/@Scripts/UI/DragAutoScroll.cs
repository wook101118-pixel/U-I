using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class DragAutoScroll : MonoBehaviour
{
    [SerializeField] private float edgeSize      = 40f;
    [SerializeField] private float outsideSize   = 80f;
    [SerializeField] private float maxSpeed      = 900f;

    public static int ActiveDrags { get; set; }

    private ScrollRect    _scroll;
    private RectTransform _viewport;

    private void Awake()
    {
        _scroll   = GetComponent<ScrollRect>();
        _viewport = _scroll.viewport != null ? _scroll.viewport : (RectTransform)transform;
    }

    private void LateUpdate()
    {
        if (ActiveDrags <= 0 || _scroll.content == null || Mouse.current == null) return;

        float scrollable = _scroll.content.rect.height - _viewport.rect.height;
        if (scrollable <= 0f) return;

        var canvas = _viewport.GetComponentInParent<Canvas>();
        var cam    = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;

        Vector2 screen = Mouse.current.position.ReadValue();
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_viewport, screen, cam, out Vector2 local)) return;

        Rect rect = _viewport.rect;

        if (local.x < rect.xMin || local.x > rect.xMax) return;

        float direction = 0f; 
        float strength  = 0f; 

        if (local.y < rect.yMin + edgeSize && local.y > rect.yMin - outsideSize)
        {
            direction = -1f;
            strength  = Mathf.InverseLerp(rect.yMin + edgeSize, rect.yMin - outsideSize, local.y);
        }
        else if (local.y > rect.yMax - edgeSize && local.y < rect.yMax + outsideSize)
        {
            direction = 1f;
            strength  = Mathf.InverseLerp(rect.yMax - edgeSize, rect.yMax + outsideSize, local.y);
        }

        if (direction == 0f || strength <= 0f) return;

        float pixels = maxSpeed * strength * Time.unscaledDeltaTime;
        _scroll.StopMovement();
        _scroll.verticalNormalizedPosition =
            Mathf.Clamp01(_scroll.verticalNormalizedPosition + direction * pixels / scrollable);
    }
}
