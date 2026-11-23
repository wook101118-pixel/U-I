using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using System.Collections.Generic;

 public class FileBrowserController : MonoBehaviour
 { 
    [SerializeField]
    private RectTransform               folderContent;
    [SerializeField]
    private FolderItemView              folderPrefab;
    [SerializeField]
    private FolderItemView              childFolderPrefab;
    [SerializeField]
    private string                      initialFolderId = "World";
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
    [SerializeField]
    private BreadcrumbPath              breadcrumb;

    [Header("Folder Tree Root")]
    [SerializeField]
    private bool                        showDriveRoot = true;
    [SerializeField]
    private string                      pcLabel = "내 PC";
    [SerializeField]
    private Sprite                      pcIcon;
    [SerializeField]
    private Sprite                      driveIcon;
    [SerializeField]
    private Sprite                      usersIcon;
    [SerializeField]
    private DriveStorageView            driveElementPrefab;

    [Header("World File")]
    [SerializeField]
    private RectTransform               explorerWindow;
    [SerializeField]
    private sung_wook.WorldFilePickup   worldFilePrefab;
    [SerializeField]
    private FileObjectDataSO            defaultWorldObjectData;
    [SerializeField]
    private string                      pickupFolderId = FileSystemState.DefaultPickupFolderId;
    [SerializeField]
    private UacDialog                   uacDialogPrefab;

    [SerializeField]
    private ExplorerContextMenu         contextMenuPrefab;
    [SerializeField]
    private ZipExtractDialog            zipExtractDialogPrefab;
    [SerializeField]
    private RecoveryFolder              recoveryFolder;

    private ExplorerContextMenu         contextMenu;
    private ExplorerFileActions         actions;

    private readonly List<FileItemView>   items       = new();
    private readonly List<FolderItemView> folderItems = new();
    private DriveStorageView              driveElement;

    private readonly Dictionary<string, FolderItemView> treeItems        = new();
    private readonly Dictionary<string, string>         treeParents      = new();
    private readonly HashSet<string>                    collapsedFolders = new();

    private FileSystemService           service;
    private string                      currentFolderId = FileSystemService.RootId;
    private bool                        refreshRequested;

    public string                       SelectedNodeId { get; private set; }
    public bool                         IsDragging     { get; private set; }
    public FileSystemService            Service => service;
    public FileSystemState              State   => state;

    public ExplorerFileActions          Actions => actions ??= new ExplorerFileActions(state, MoveTo, new ExplorerFileActions.Settings
    {
        explorerWindow         = explorerWindow,
        worldFilePrefab        = worldFilePrefab,
        defaultWorldObjectData = defaultWorldObjectData,
        pickupFolderId         = pickupFolderId,
        uacDialogPrefab        = uacDialogPrefab,
        zipExtractDialogPrefab = zipExtractDialogPrefab,
        recoveryFolder         = recoveryFolder,
        fallbackParent         = transform,
    });

    public event System.Action<string>  MoveRejectedByCapacity;

    private void Start()
    {
        service = state.Service;
        service.Changed += Refresh;

        parentButton.onClick.AddListener(GoToParentFolder);

        currentFolderId = initialFolderId;

        CreateFolderList();
        RebuildView();
    }

    private const string PcKey    = "tree:PC";
    private const string DriveKey = "tree:C";
    private const string UsersKey = "tree:Users";

    public const string PcFolderId    = "pc:MyPC";
    public const string DriveFolderId = "drive:C";

    private bool IsPc(string folderId)    => showDriveRoot && folderId == PcFolderId;
    private bool IsDrive(string folderId) => showDriveRoot && folderId == DriveFolderId;

    private void CreateFolderList()
    {
        if (showDriveRoot)
        {
            AddVirtualItem(PcKey, null, pcLabel, pcIcon, 0, PcFolderId);
            AddVirtualItem(DriveKey, PcKey, "C", driveIcon, 1, DriveFolderId);
            AddVirtualItem(UsersKey, DriveKey, "Users", usersIcon, 2, FileSystemService.RootId);
            AddFolderItems(FileSystemService.RootId, 3, UsersKey);
        }
        else
        {
            AddFolderItems(FileSystemService.RootId, 0, null);
        }

        UpdateTreeVisibility();
    }
    private void AddVirtualItem(string key, string parentKey, string label, Sprite icon, int depth, string openFolderId)
    {
        var item = Instantiate(folderPrefab, folderContent);
        item.BindVirtual(this, openFolderId, label, icon);
        item.ConfigureTree(depth, true, !collapsedFolders.Contains(key), key);

        treeItems[key]   = item;
        treeParents[key] = parentKey;
    }

    private void AddFolderItems(string parentId, int depth, string parentKey)
    {
        foreach (var folderId in GetChildFolderIds(parentId))
        {
            var item = Instantiate(folderPrefab, folderContent);
            item.Bind(this, folderId, state.FolderDefines[folderId]);
            item.ConfigureTree(depth, GetChildFolderIds(folderId).Any(), !collapsedFolders.Contains(folderId), folderId);

            treeItems[folderId]   = item;
            treeParents[folderId] = parentKey;
            AddFolderItems(folderId, depth + 1, folderId);
        }
    }

    private IEnumerable<string> GetChildFolderIds(string parentId)
    {
        return service.GetChildren(parentId)
            .Where(node => node.IsFolder && state.FolderDefines.ContainsKey(node.Id))
            .OrderBy(node => node.Name)
            .Select(node => node.Id);
    }

    public void ToggleFolderExpanded(string treeKey)
    {
        if (!collapsedFolders.Remove(treeKey))
        {
            collapsedFolders.Add(treeKey);
        }

        UpdateTreeVisibility();
    }

    private void UpdateTreeVisibility()
    {
        foreach (var pair in treeItems)
        {
            pair.Value.gameObject.SetActive(AreAncestorsExpanded(pair.Key));
            pair.Value.SetExpanded(!collapsedFolders.Contains(pair.Key));
        }
    }

    private bool AreAncestorsExpanded(string treeKey)
    {
        treeParents.TryGetValue(treeKey, out var parent);
        while (parent != null)
        {
            if (collapsedFolders.Contains(parent)) return false;
            treeParents.TryGetValue(parent, out parent);
        }

        return true;
    }
    
    public void OpenFolder(string folderId)
    {
        if (service == null) return;

        bool isVirtual = IsPc(folderId) || IsDrive(folderId);
        if (!isVirtual && (!service.TryGetNode(folderId, out var node) || !node.IsFolder))
        {
            return;
        }

        currentFolderId = folderId;
        SelectedNodeId = null;

        Refresh();
    }

    public void GoToParentFolder()
    {
        if (service == null || IsPc(currentFolderId)) return;

        if (IsDrive(currentFolderId))
        {
            OpenFolder(PcFolderId);
            return;
        }

        if (currentFolderId == FileSystemService.RootId)
        {
            if (showDriveRoot) OpenFolder(DriveFolderId);
            return;
        }

        if (service.TryGetNode(currentFolderId, out var node) && node.ParentId != null)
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

        bool moved = service.Move(nodeId, folderId);

        if (!moved && service.IsFull(folderId) &&
            service.TryGetNode(nodeId, out var node) && node.ParentId != folderId)
        {
            MoveRejectedByCapacity?.Invoke(folderId);
        }

        if (!moved) Actions.ExplainRejectedMove(nodeId, folderId);

        return moved;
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

    public void SelectFile(string nodeId)
    {
        SelectedNodeId = nodeId;
    }

    #region File Actions (ExplorerFileActions 로 넘긴다)

    public bool IsOutsideWindow(Vector2 screenPosition, Camera eventCamera) => Actions.IsOutsideWindow(screenPosition, eventCamera);
    public bool DropToWorld(string fileId)                                => Actions.DropToWorld(fileId);
    public bool AddToZip(string fileId, string zipId)                      => Actions.AddToZip(fileId, zipId);
    public bool Unlock(string fileId, string keyFileId)                    => Actions.Unlock(fileId, keyFileId);
    public bool SendToRecovery(string fileId)                              => Actions.SendToRecovery(fileId);
    public bool TryExecute(string fileId)                                  => Actions.TryExecute(fileId);
    public bool OpenExtractDialog(string zipId)                            => Actions.OpenExtractDialog(zipId);

    public void ShowContextMenu(string fileId, Vector2 screenPosition)
    {
        if (service == null || contextMenuPrefab == null) return;

        var options = FileContextMenuBuilder.Build(state, Actions, fileId);
        if (options.Count == 0) return;

        if (contextMenu == null) contextMenu = Instantiate(contextMenuPrefab, Actions.DialogParent);
        contextMenu.Show(screenPosition, options);
    }

    private void OnDisable()
    {
        actions?.CloseDialogs();
    }

    #endregion

    private List<(string, string)> GetBreadcrumb(string folderId)
    {
        var chain = new List<(string, string)>();

        if (IsPc(folderId))
        {
            chain.Add((PcFolderId, pcLabel));
            return chain;
        }

        if (IsDrive(folderId))
        {
            chain.Add((PcFolderId, pcLabel));
            chain.Add((DriveFolderId, "C"));
            return chain;
        }

        string id = folderId;
        while (id != null && id != FileSystemService.RootId && service.TryGetNode(id, out var node))
        {
            chain.Add((node.Id, node.Name));
            id = node.ParentId;
        }

        chain.Add((FileSystemService.RootId, "Users"));
        chain.Add((showDriveRoot ? DriveFolderId : FileSystemService.RootId, "C"));
        if (showDriveRoot) chain.Add((PcFolderId, pcLabel));
        chain.Reverse();
        return chain;
    }

    private void RebuildView()
    {
        foreach (var item in items)
        {
            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }

        items.Clear();

        foreach (var folderItem in folderItems)
        {
            folderItem.gameObject.SetActive(false);
            Destroy(folderItem.gameObject);
        }

        folderItems.Clear();

        if (driveElement != null)
        {
            driveElement.gameObject.SetActive(false);
            Destroy(driveElement.gameObject);
            driveElement = null;
        }

        if (breadcrumb != null)
        {
            breadcrumb.SetPath(GetBreadcrumb(currentFolderId));
        }
        else if (pathText != null)
        {
            pathText.text = service.GetPath(currentFolderId);
        }

        if (IsPc(currentFolderId) || IsDrive(currentFolderId))
        {
            bool atPc = IsPc(currentFolderId);
            parentButton.interactable = !atPc;
            currentFolderDropTarget.enabled = false;

            if (atPc && driveElementPrefab != null)
            {
                driveElement = Instantiate(driveElementPrefab, content);
                driveElement.Bind(this, DriveFolderId, driveIcon);
                return;
            }

            var child = Instantiate(childFolderPrefab != null ? childFolderPrefab : folderPrefab, content);
            if (atPc) child.BindVirtual(this, DriveFolderId, "C", driveIcon);
            else      child.BindVirtual(this, FileSystemService.RootId, "Users", usersIcon);
            folderItems.Add(child);
            return;
        }

        parentButton.interactable =
            currentFolderId != FileSystemService.RootId || showDriveRoot;

        currentFolderDropTarget.enabled = true;
        currentFolderDropTarget.Bind(this, currentFolderId);

        var childFolders = service.GetChildren(currentFolderId).Where(node => node.IsFolder && state.FolderDefines.ContainsKey(node.Id)) .OrderBy(node => node.Name);

        foreach (var node in childFolders)
        {
            var folderItem = Instantiate(childFolderPrefab != null ? childFolderPrefab : folderPrefab, content);

            folderItem.Bind(this, node.Id, state.FolderDefines[node.Id]);
            folderItems.Add(folderItem);
        }

        var files = service.GetChildren(currentFolderId)
            .Where(node => !node.IsFolder)
            .OrderBy(node => node.Name);

        foreach (var node in files)
        {
            var define = state.FileDefines[node.Id];
            var item = Instantiate(itemPrefab, content);

            item.Bind(this, node, define.fileIcon, dragLayer);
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