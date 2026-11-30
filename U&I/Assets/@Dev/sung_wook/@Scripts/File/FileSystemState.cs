using System.Collections.Generic;
using UnityEngine;

public class FileSystemState : MonoBehaviour
{
    public const string DefaultPickupFolderId = "Download";

    [SerializeField]
    private StageDataSO                                 stageData;
    public FileSystemService                            Service { get; private set; }
    public bool                                         IsInitialized => Service != null;
    public IReadOnlyDictionary<string, FolderDefineSO>  FolderDefines { get; private set; } = new Dictionary<string, FolderDefineSO>();
    public IReadOnlyDictionary<string, FileDefineSO>    FileDefines   { get; private set; } = new Dictionary<string, FileDefineSO>();

    private Dictionary<string, FileDefineSO>            fileDefines;
    private readonly HashSet<string>                    newFiles = new();

    public bool                                         PickupNotice { get; private set; }

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        var service           = new FileSystemService();
        var folderDefines     = new Dictionary<string, FolderDefineSO>();
        fileDefines           = new Dictionary<string, FileDefineSO>();
        var registeredFolders = new HashSet<string> { FileSystemService.RootId };
        var pendingFolders    = new List<FolderPlacement>(stageData.folderDefines);

        while (pendingFolders.Count > 0)
        {
            bool progressed = false;

            for (int i = pendingFolders.Count - 1; i >= 0; i--)
            {
                FolderPlacement placement = pendingFolders[i];
                string parentId = GetParentId(placement.parentFolderID);
                if (!registeredFolders.Contains(parentId))
                {
                    continue;
                }

                string folderName = string.IsNullOrWhiteSpace(placement.displayName)
                    ? placement.defineSO.folderName
                    : placement.displayName;
                service.AddNode(placement.instanceID, folderName, true, parentId);

                folderDefines.Add(placement.instanceID, placement.defineSO);

                registeredFolders.Add(placement.instanceID);
                pendingFolders.RemoveAt(i);

                progressed = true;
            }

            if (!progressed)
            {
                Debug.LogWarning("[FileSystemState] 부모 폴더를 찾을 수 없는 폴더가 있습니다.", this);
                break;
            }
        }

        foreach (FilePlacement placement in stageData.fileDefines)
        {
            fileDefines.Add(placement.instanceID, placement.defineSO);
            service.AddNode(placement.instanceID, placement.defineSO.fileName, false, GetParentId(placement.parentFolderID));
        }

        FolderDefines = folderDefines;
        FileDefines   = fileDefines;
        Service       = service;
    }

    private static string GetParentId(string parentFolderId)
    {
        return string.IsNullOrWhiteSpace(parentFolderId) ? FileSystemService.RootId : parentFolderId;
    }

    #region Runtime Files
    public bool RegisterFile(string instanceId, FileDefineSO define, string parentFolderId)
    {
        if (Service == null || define == null || string.IsNullOrEmpty(instanceId)) return false;
        if (Service.TryGetNode(instanceId, out _)) return false;

        string parentId = GetParentId(parentFolderId);
        if (!Service.TryGetNode(parentId, out var parent) || !parent.IsFolder) return false;

        fileDefines[instanceId] = define;
        Service.AddNode(instanceId, define.fileName, false, parentId);

        newFiles.Add(instanceId);
        PickupNotice = true;
        return true;
    }
    public bool RemoveFile(string instanceId)
    {
        return Service != null && Service.RemoveNode(instanceId);
    }

    public void ClearPickupNotice()
    {
        PickupNotice = false;
    }

    public bool HasNewFileIn(string folderId)
    {
        if (Service == null || newFiles.Count == 0) return false;

        foreach (string fileId in newFiles)
        {
            if (Service.TryGetNode(fileId, out var node) && node.ParentId == folderId) return true;
        }

        return false;
    }

    public void MarkFolderSeen(string folderId)
    {
        if (Service == null || newFiles.Count == 0) return;

        newFiles.RemoveWhere(fileId => !Service.TryGetNode(fileId, out var node) || node.ParentId == folderId);
    }

    #endregion

}
