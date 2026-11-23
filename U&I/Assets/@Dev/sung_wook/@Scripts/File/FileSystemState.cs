using System.Collections.Generic;
using UnityEngine;

public partial class FileSystemState : MonoBehaviour
{
    public const string DefaultPickupFolderId = "Download";

    [SerializeField]
    private StageDataSO                                 stageData;
    public FileSystemService                            Service { get; private set; }
    public bool                                         IsInitialized => Service != null;
    public IReadOnlyDictionary<string, FolderDefineSO>  FolderDefines { get; private set; } = new Dictionary<string, FolderDefineSO>();
    public IReadOnlyDictionary<string, FileDefineSO>    FileDefines   { get; private set; } = new Dictionary<string, FileDefineSO>();

    private Dictionary<string, FileDefineSO>            fileDefines;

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
                service.SetCapacity(placement.instanceID, placement.capacity);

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
            SetStatus(placement.instanceID, placement.corrupted, placement.lockKey);

            if (!string.IsNullOrWhiteSpace(placement.zipID))
            {
                AddZipEntry(placement.zipID, placement.instanceID);
                continue;
            }

            service.AddNode(placement.instanceID, placement.defineSO.fileName, false, GetParentId(placement.parentFolderID));
        }

        service.AddMoveRule((file, _) => !IsLocked(file.Id) || IsZip(file.Id));

        FolderDefines = folderDefines;
        FileDefines   = fileDefines;
        Service       = service;
    }

    private static string GetParentId(string parentFolderId)
    {
        return string.IsNullOrWhiteSpace(parentFolderId) ? FileSystemService.RootId : parentFolderId;
    }

    #region Drive

    public int DriveCapacity => stageData != null ? Mathf.Max(0, stageData.driveCapacity) : 0;

    
    public int DriveUsed => Service != null ? Service.GetTotalFileCount() : 0;

    public bool HasDriveSpace(int count)
    {
        return DriveCapacity <= 0 || DriveUsed + count <= DriveCapacity;
    }

    #endregion

    #region Runtime Files
    public bool RegisterFile(string instanceId, FileDefineSO define, string parentFolderId)
    {
        if (Service == null || define == null || string.IsNullOrEmpty(instanceId)) return false;
        if (Service.TryGetNode(instanceId, out _)) return false;

        string parentId = GetParentId(parentFolderId);
        if (!Service.TryGetNode(parentId, out var parent) || !parent.IsFolder) return false;
        if (Service.IsFull(parentId)) return false;
        if (!HasDriveSpace(1)) return false;

        fileDefines[instanceId] = define;
        Service.AddNode(instanceId, define.fileName, false, parentId);
        return true;
    }
    public bool RemoveFile(string instanceId)
    {
        return Service != null && Service.RemoveNode(instanceId);
    }

    #endregion

}
