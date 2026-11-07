using System.Collections.Generic;
using UnityEngine;
using sung_wook.Utils;

public enum FileType
{
    World,
    System,
}

public class FileSystemState : MonoSingleton<FileSystemState>
{
    [SerializeField]
    private StageDataSO                                 stageData;

    public FileSystemService                            Service { get; private set; }

    public bool                                         IsInitialized => Service != null;
    
    public IReadOnlyDictionary<string, FolderDefineSO>  FolderDefines { get; private set; } = 
        new Dictionary<string, FolderDefineSO>();

    public IReadOnlyDictionary<string, FileDefineSO>    FileDefines { get; private set; } =
        new Dictionary<string, FileDefineSO>();

    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }

    private void Initialize()
    {
        var service = new FileSystemService();
        var folderDefines = new Dictionary<string, FolderDefineSO>();
        var fileDefines = new Dictionary<string, FileDefineSO>();
        var registeredFolders = new HashSet<string> { FileSystemService.RootId };
        var pendingFolders = new List<FolderPlacement>(stageData.folderDefines);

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

                service.AddNode(placement.instanceID, placement.defineSO.folderName, true, parentId);

                folderDefines.Add(placement.instanceID, placement.defineSO);

                registeredFolders.Add(placement.instanceID);
                pendingFolders.RemoveAt(i);

                progressed = true;
            }
        }
        
        foreach (FilePlacement placement in stageData.fileDefines)
        {
            service.AddNode(placement.instanceID, placement.defineSO.fileName, false, GetParentId(placement.parentFolderID));
            fileDefines.Add(placement.instanceID, placement.defineSO);
        }
        
        FolderDefines = folderDefines;
        FileDefines = fileDefines;
        Service = service;
    }

    private static string GetParentId(string parentFolderId)
    {
        return string.IsNullOrWhiteSpace(parentFolderId) ? FileSystemService.RootId : parentFolderId;
    }
}