using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(FileItemDragHandler))]
public class FileItemView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] 
    private TextMeshProUGUI        fileNameText;
    [SerializeField] 
    private Image                  fileIcon;

    private FileBrowserController  browserController;

    public string                  NodeId { get; private set; }
    public bool                    IsFolder { get; private set; }

    public Sprite                  Icon => fileIcon != null ? fileIcon.sprite : null;

    public void Bind(FileBrowserController browser, FileNode node, Sprite icon, RectTransform dragLayer)
    {
        this.browserController = browser;

        NodeId = node.Id;
        IsFolder = node.IsFolder;

        if (fileNameText != null)
        {
            fileNameText.text = node.Name;
        }

        if (fileIcon != null)
        {
            fileIcon.sprite = icon;
            fileIcon.enabled = icon != null;
        }

        GetComponent<FileItemDragHandler>().Initialize(browser, this, dragLayer);
        
        if (TryGetComponent<FolderDropTarget>(out var target))
        {
            target.enabled = IsFolder;

            if (IsFolder)
            {
                target.Bind(browser, NodeId);
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || browserController == null)
        {
            return;
        }
        
        browserController.SelectFolder(NodeId);

        if (IsFolder && eventData.clickCount == 2)
        {
            browserController.OpenFolder(NodeId);
        }
    }
}