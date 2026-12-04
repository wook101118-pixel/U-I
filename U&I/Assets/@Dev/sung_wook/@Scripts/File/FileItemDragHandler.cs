using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class FileItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private FileBrowserController  browser;
    private FileItemView           itemView;
    private RectTransform          dragLayer;
    private RectTransform          ghost;
    private CanvasGroup            canvasGroup;

    private float                  originalAlpha;

    public bool                    IsDragging { get; private set; }
    
    private bool                   originalBlocksRaycasts;
    private Vector2                ghostGrabOffset;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Initialize(FileBrowserController browser, FileItemView itemView, RectTransform dragLayer)
    {
        this.browser   = browser;
        this.itemView  = itemView;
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
        DragAutoScroll.ActiveDrags++;
        SoundManager.Instance.PlaySFX((int)SfxId.FileGrab);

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

        Vector3 sourceScale = source.lossyScale;
        Vector3 layerScale  = dragLayer.lossyScale;
        ghost.localScale = new Vector3(
            layerScale.x != 0f ? sourceScale.x / layerScale.x : 1f,
            layerScale.y != 0f ? sourceScale.y / layerScale.y : 1f,
            1f);
        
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
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (IsDragging)
        {
            MoveGhost(eventData);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        bool dropToWorld = IsDragging && browser != null && itemView != null &&
                           browser.IsOutsideWindow(eventData.position, eventData.pressEventCamera);
        string nodeId = itemView != null ? itemView.NodeId : null;

        EndDrag();

        if (dropToWorld) browser.DropToWorld(nodeId);
        else             ClickFallback.TryClick(eventData);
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

        DragAutoScroll.ActiveDrags = Mathf.Max(0, DragAutoScroll.ActiveDrags - 1);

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
