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

    private float                  originalAlpha;
    private bool                   riginalBlocksRaycasts;

    public bool                    IsDragging { get; private set; }
    
    private bool                   originalBlocksRaycasts;
    private Vector2                ghostGrabOffset;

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
            dragLayer == null || IsDragging || itemView.transform is not RectTransform source)
        {
            return; 
        }

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                dragLayer, eventData.position, eventData.pressEventCamera, out Vector2 pointerPosition))
        {
            return;
        }

        if (!browser.BeginItemDrag())
        {
            return;
        }
            
        IsDragging = true;

        originalAlpha = canvasGroup.alpha;
        originalBlocksRaycasts = canvasGroup.blocksRaycasts;

        Vector2 rowSize = source.rect.size;
        Vector2 rowPivot = (Vector2)dragLayer.InverseTransformPoint(source.position);
        
        ghost = Instantiate(source, dragLayer, false);
        ghost.name = "FileDragGhost";
        ghost.SetAsLastSibling();

        ghost.anchorMin = dragLayer.pivot;
        ghost.anchorMax = dragLayer.pivot;
        ghost.sizeDelta = rowSize;
        
        var ghostGroup = ghost.GetComponent<CanvasGroup>();
        ghostGroup.alpha = originalAlpha * 0.85f;
        ghostGroup.blocksRaycasts = false;
        ghostGroup.interactable = false;

        ghost.GetComponent<FileItemView>().enabled = false;
        ghost.GetComponent<FileItemDragHandler>().enabled = false;

        if (ghost.TryGetComponent(out FolderDropTarget dropTarget))
        {
            dropTarget.enabled = false;
        }

        ghostGrabOffset = rowPivot - pointerPosition;
        ghost.anchoredPosition = pointerPosition + ghostGrabOffset;
        
        canvasGroup.alpha = originalAlpha * 0.5f;
        canvasGroup.blocksRaycasts = false;

        // var ghostObject = new GameObject("FileDragGhost", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        //
        // ghost = ghostObject.GetComponent<RectTransform>();
        // ghost.SetParent(dragLayer, false);
        // ghost.sizeDelta = new Vector2(32f, 32f);
        //
        // var image = ghostObject.GetComponent<Image>();
        // image.sprite = itemView.Icon;
        // image.preserveAspect = true;
        // image.raycastTarget = false;
        //
        // MoveGhost(eventData);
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

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                dragLayer, eventData.position, eventData.pressEventCamera, out Vector2 pointerPosition))
        {
            ghost.localPosition = pointerPosition + ghostGrabOffset;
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
