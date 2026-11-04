using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using System.Collections.Generic;

 public class FileBrowserController : MonoBehaviour
 {
    [SerializeField] 
    private FileSystemState             state;
    [SerializeField] 
    private RectTransform               content;
    [SerializeField] 
    private FileItemView                itemPrefab;
    [SerializeField]
    private TextMeshProUGUI             pathText;
    [SerializeField]
    private Button                      parentButton;
    [SerializeField] 
    private RectTransform               dragLayer;
    [SerializeField] 
    private FolderDropTarget            currentFolderDropTarget;

    private readonly List<FileItemView> items = new();

    private FileSystemService           service;
    private string                      currentFolderId = FileSystemService.RootId;
    private bool                        refreshRequested;

    public string                       SelectedNodeId { get; private set; }
    public bool                         IsDragging { get; private set; }

    private void Start()
    {
        if (service != null)
        {
            return;
        }

        service = state.Service;
        service.Changed += Refresh;
        
        parentButton.onClick.AddListener(GoToParentFolder);

        RebuildView();
    }
    
    public void OpenFolder(string folderId)
    {
        if (service == null || !service.TryGetNode(folderId, out var node) || !node.IsFolder)
        {
            return;
        }

        currentFolderId = folderId;
        SelectedNodeId = null;

        Refresh();
    }

    public void GoToParentFolder()
    {
        if (service != null && service.TryGetNode(currentFolderId, out var node) && node.ParentId != null)
        {
            OpenFolder(node.ParentId);
        }
    }
    
    public void SelectFolder(string nodeId)
    {
        SelectedNodeId = nodeId;
    }

    public bool MoveTo(string nodeId, string folderId)
    {
        if (service == null)
        {
            return false;
        }

        return service.Move(nodeId, folderId);
    }
    
    public void Refresh()
    {
        refreshRequested = true;
    }

    private void LateUpdate()
    {
        if (service == null || !refreshRequested || IsDragging)
        {
            return;
        }

        refreshRequested = false;
        RebuildView();
    }

    private void RebuildView()
    {
        foreach (var item in items)
        {
            if (item == null) continue;

            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }

        items.Clear();

        if (pathText != null)
        {
            pathText.text = service.GetPath(currentFolderId);
        }

        if (parentButton != null)
        {
            parentButton.interactable = currentFolderId != FileSystemService.RootId;
        }

        if (currentFolderDropTarget != null)
        {
            currentFolderDropTarget.Bind(this, currentFolderId);
        }

        var children = service.GetChildren(currentFolderId)
            .OrderByDescending(node => node.IsFolder)
            .ThenBy(node => node.Name);

        foreach (var node in children)
        {
            Sprite icon = null;

            if (node.IsFolder && state.FolderDefines.TryGetValue(node.Id, out var folder))
            {
                icon = folder.folderIcon;
            }
            else if (!node.IsFolder && state.FileDefines.TryGetValue(node.Id, out var file))
            {
                icon = file.fileIcon;
            }

            var item = Instantiate(itemPrefab, content);

            item.Bind(this, node, icon, dragLayer);
            items.Add(item);
        }
    }

    public bool BeginItemDrag()
    {
        if (IsDragging)
        {
            return false;
        }

        IsDragging = true;
        return true;
    }

    public void EndItemDrag()
    {
        IsDragging = false;
        Refresh();
    }

    private void OnDestroy()
    {
        if (service != null)
        {
            service.Changed -= Refresh;
        }

        if (parentButton != null)
        {
            parentButton.onClick.RemoveListener(GoToParentFolder);
        }
    }
}