using UnityEngine;
using UnityEngine.EventSystems;

public class FolderDropTarget : MonoBehaviour, IDropHandler
{
    [SerializeField] 
    private FileBrowserController  browser;
    [SerializeField] 
    private string                 folderId;

    public void Bind(FileBrowserController browser, string folderId)
    {
        this.browser = browser;
        this.folderId = folderId;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (browser == null || eventData.pointerDrag == null)
            return;

        var source = eventData.pointerDrag;

        if (!source.TryGetComponent<FileItemView>(out var item) ||
            !source.TryGetComponent<FileItemDragHandler>(out var drag) ||
            !drag.IsDragging)
        {
            return;
        }

        browser.MoveTo(item.NodeId, folderId);
    }
}