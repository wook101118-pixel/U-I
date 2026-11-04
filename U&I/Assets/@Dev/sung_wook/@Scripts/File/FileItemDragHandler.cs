using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class FileItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private FileBrowserController  browser;
    private FileItemView           itemView;
    private RectTransform          dragLayer;
    private RectTransform          ghost;
    private CanvasGroup            canvasGroup;

    private float originalAlpha;
    private bool originalBlocksRaycasts;

    public bool IsDragging { get; private set; }

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Initialize(FileBrowserController browser, FileItemView itemView, RectTransform dragLayer)
    {
        this.browser = browser;
        this.itemView = itemView;
        this.dragLayer = dragLayer;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || browser == null || itemView == null || 
            dragLayer == null || IsDragging || !browser.BeginItemDrag())
        {
            return;
        }

        IsDragging = true;

        originalAlpha = canvasGroup.alpha;
        originalBlocksRaycasts = canvasGroup.blocksRaycasts;
        
        canvasGroup.alpha = originalAlpha * 0.5f;
        canvasGroup.blocksRaycasts = false;

        var ghostObject = new GameObject("FileDragGhost", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));

        ghost = ghostObject.GetComponent<RectTransform>();
        ghost.SetParent(dragLayer, false);
        ghost.sizeDelta = new Vector2(32f, 32f);

        var image = ghostObject.GetComponent<Image>();
        image.sprite = itemView.Icon;
        image.preserveAspect = true;
        image.raycastTarget = false;

        MoveGhost(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (IsDragging)
            MoveGhost(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        EndDrag();
    }

    private void OnDisable()
    {
        EndDrag();
    }

    private void MoveGhost(PointerEventData eventData)
    {
        if (ghost == null)
        {
            return;
        }

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(dragLayer, eventData.position, eventData.pressEventCamera, out var localPoint))
        {
            ghost.localPosition = new Vector3(localPoint.x, localPoint.y, 0f);
        }
    }

    private void EndDrag()
    {
        if (!IsDragging)
        {
            return;
        }

        IsDragging = false;

        if (ghost != null)
        {
            Destroy(ghost.gameObject);
        }

        ghost = null;

        canvasGroup.alpha = originalAlpha;
        canvasGroup.blocksRaycasts = originalBlocksRaycasts;

        if (browser != null)
        {
            browser.EndItemDrag();
        }
    }
}
