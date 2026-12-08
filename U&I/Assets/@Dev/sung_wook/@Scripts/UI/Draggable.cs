using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private float returnDuration = 0.35f;

    private Transform        canvas;
    private RectTransform    canvasRect;
    private RectTransform    rect;
    private CanvasGroup      canvasGroup;
    private Vector2          dragOffset;
    private float            originalAlpha;
    private Coroutine        returning;
    private bool             dragging;
    private Vector3          dragStartPosition;
    private Vector2          canvasSize;

    private void Awake()
    {
        Canvas rootCanvas  = GetComponentInParent<Canvas>().rootCanvas;
        canvas             = rootCanvas.transform;
        canvasRect         = rootCanvas.GetComponent<RectTransform>();

        rect               = GetComponent<RectTransform>();
        canvasGroup        = GetComponent<CanvasGroup>();

        foreach (var scroll in GetComponentsInChildren<UnityEngine.UI.ScrollRect>(true))
        {
            if (!scroll.TryGetComponent(out DragClickFallback _)) scroll.gameObject.AddComponent<DragClickFallback>();
        }
    }

    private void OnEnable()
    {
        canvasSize = canvasRect.rect.size;
    }

    private void LateUpdate()
    {
        Vector2 size = canvasRect.rect.size;
        if (size == canvasSize) return;

        canvasSize = size;
        if (dragging) return;

        if (returning != null)
        {
            StopCoroutine(returning);
            returning = null;
        }

        if (TryGetComponent(out ExplorerWindow window)) window.FinishAnimation();
        rect.position += UIBounds.GetWorldFix(rect, canvasRect);
    }

    private void OnDisable()
    {
        if (returning != null)
        {
            StopCoroutine(returning);
            returning = null;
        }

        RestoreRaycasts();
    }

    private void RestoreRaycasts()
    {
        if (!dragging) return;

        dragging = false;
        if (canvasGroup != null)
        {
            canvasGroup.alpha = originalAlpha;
            canvasGroup.blocksRaycasts = true;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (returning != null)
        {
            StopCoroutine(returning);
            returning = null;
        }

        if (TryGetComponent(out ExplorerWindow window)) window.FinishAnimation();

        transform.SetParent(canvas);
        transform.SetAsLastSibling();
        dragStartPosition = rect.localPosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);
        dragOffset = (Vector2)rect.localPosition - localPoint;

        if (canvasGroup != null)
        {
            originalAlpha = canvasGroup.alpha;
            canvasGroup.alpha = originalAlpha * 0.99f;
            canvasGroup.blocksRaycasts = false;
        }
        dragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);

        rect.localPosition = localPoint + dragOffset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        RestoreRaycasts();

        if (ClickFallback.TryClick(eventData))
        {
            rect.localPosition = dragStartPosition;
            return;
        }

        ReturnInsideCanvas();
    }

    public void ReturnInsideCanvas()
    {
        Vector3 fix = UIBounds.GetWorldFix(rect, canvasRect);
        if (fix.sqrMagnitude < 0.0001f || !isActiveAndEnabled) return;

        if (returning != null) StopCoroutine(returning);
        returning = StartCoroutine(MoveBy(fix));
    }

    private IEnumerator MoveBy(Vector3 worldDelta)
    {
        Vector3 start    = rect.position;
        Vector3 target   = start + worldDelta;
        float   duration = Mathf.Max(0.01f, returnDuration);

        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            rect.position = Vector3.LerpUnclamped(start, target, Easing.OutQuart(t / duration));
            yield return null;
        }

        rect.position = target;
        returning = null;
    }
}
