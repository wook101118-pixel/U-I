using System;
using System.Collections;
using UnityEngine;

public class ExplorerWindow : MonoBehaviour
{
    [SerializeField] private float   openDuration  = 0.5f;
    [SerializeField] private float   closeDuration = 0.15f;
    [SerializeField] private Vector2 playerGap     = new(24f, 72f);
    [SerializeField] private float   headHeight    = 1.2f;

    [SerializeField] private CanvasGroup[] contents;
    [SerializeField] private float         contentFadeTime = 0.08f;

    private RectTransform _rect;
    private RectTransform _canvasRect;
    private Canvas        _canvas;
    private Vector3       _baseScale;
    private Coroutine     _animation;
    private Vector3       _targetPosition;
    private Action        _onClosed;

    public bool IsAnimating => _animation != null;

    private void Awake()
    {
        _rect       = (RectTransform)transform;
        _baseScale  = _rect.localScale;
        _canvas     = GetComponentInParent<Canvas>().rootCanvas;
        _canvasRect = (RectTransform)_canvas.transform;
    }

    private void OnDisable()
    {
        if (_animation != null)
        {
            StopCoroutine(_animation);
        }
        
        _animation = null;
        _rect.localScale = _baseScale;
        SetContentAlpha(1f);
    }

    public void PlayOpen(Vector3 playerWorldPosition, float facing)
    {
        StopAnimation();

        _rect.localScale = _baseScale;
        SetContentAlpha(0f);

        Vector3 head        = PlayerHeadOnCanvas(playerWorldPosition);
        Vector3 size        = UIBounds.GetWorldSize(_rect);
        Vector3 pivotOffset = _rect.position - UIBounds.GetWorldCenter(_rect);
        Vector3 gap         = _canvasRect.TransformVector(playerGap);
        float   side        = facing < 0f ? -1f : 1f;

        Vector3 center = head + new Vector3(side * (size.x * 0.5f + gap.x), size.y * 0.5f + gap.y, 0f);
        _rect.position = center + pivotOffset;
        _rect.position += UIBounds.GetWorldFix(_rect, _canvasRect);
        _targetPosition = _rect.position;

        Vector3 start = head + pivotOffset;
        _animation = StartCoroutine(Open(start, _targetPosition));
    }

    public void PlayClose(Action onClosed)
    {
        StopAnimation();

        if (!isActiveAndEnabled)
        {
            onClosed?.Invoke();
            return;
        }

        _onClosed  = onClosed;
        _animation = StartCoroutine(Close());
    }

    public void FinishAnimation()
    {
        if (_animation == null) return;

        StopCoroutine(_animation);
        _animation = null;
        _rect.localScale = _baseScale;
        SetContentAlpha(1f);

        var closed = _onClosed;
        _onClosed = null;
        closed?.Invoke();
    }

    private void StopAnimation()
    {
        if (_animation != null) StopCoroutine(_animation);
        _animation = null;
        _onClosed  = null;
    }

    private IEnumerator Open(Vector3 from, Vector3 to)
    {
        float duration = Mathf.Max(0.01f, openDuration);

        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float k = t / duration;
            _rect.localScale = _baseScale * Easing.OutBounce(k);
            _rect.position   = Vector3.LerpUnclamped(from, to, Easing.OutQuart(k));
            yield return null;
        }

        _rect.localScale = _baseScale;
        _rect.position   = to;

        for (float t = 0f; t < contentFadeTime; t += Time.unscaledDeltaTime)
        {
            SetContentAlpha(t / contentFadeTime * 0.99f);
            yield return null;
        }

        SetContentAlpha(1f);
        _animation = null;
    }

    private IEnumerator Close()
    {
        SetContentAlpha(0f);

        float duration = Mathf.Max(0.01f, closeDuration);
        Vector3 start  = _rect.localScale;

        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float k = t / duration;
            _rect.localScale = Vector3.LerpUnclamped(start, Vector3.zero, k * k);
            yield return null;
        }

        _rect.localScale = _baseScale;
        _animation = null;

        var closed = _onClosed;
        _onClosed = null;
        closed?.Invoke();
    }
    
    private void SetContentAlpha(float alpha)
    {
        if (contents == null)
        {
            return;
        }

        foreach (var c in contents)
        {
            if (c == null) continue;
            
            c.alpha          = alpha;
            c.blocksRaycasts = alpha >= 1f;
        }
    }

    private Vector3 PlayerHeadOnCanvas(Vector3 playerWorldPosition)
    {
        var cam = Camera.main;
        if (cam == null)
        {
            return UIBounds.GetWorldCenter(_rect);
        }

        Vector2 screen   = cam.WorldToScreenPoint(playerWorldPosition + Vector3.up * headHeight);
        Camera  uiCamera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;

        return RectTransformUtility.ScreenPointToWorldPointInRectangle(_canvasRect, screen, uiCamera, out Vector3 world)
            ? world
            : UIBounds.GetWorldCenter(_rect);
    }
}
