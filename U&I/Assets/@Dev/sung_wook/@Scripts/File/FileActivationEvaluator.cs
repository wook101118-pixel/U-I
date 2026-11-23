using System;
using System.Collections.Generic;

public class FileActivationEvaluator
{
    private readonly FileSystemService                           service;

    private readonly IReadOnlyDictionary<string, FileDefineSO>   fileDefinitions;
    private readonly IReadOnlyDictionary<string, FolderDefineSO> folderDefinitions;
    private readonly Func<string, bool>                          isUsable;

    public FileActivationEvaluator(FileSystemService service, IReadOnlyDictionary<string, FileDefineSO> fileDefinitions,
        IReadOnlyDictionary<string, FolderDefineSO> folderDefinitions, Func<string, bool> isUsable = null)
    {
        this.service           = service;
        this.fileDefinitions   = fileDefinitions;
        this.folderDefinitions = folderDefinitions;
        this.isUsable          = isUsable;
    }

    public bool Evaluate(string fileInstanceId)
    {
        if (!service.TryGetNode(fileInstanceId, out FileNode file) || file.IsFolder ||
            !fileDefinitions.TryGetValue(fileInstanceId, out FileDefineSO definition) || definition == null)
        {
            return false;
        }

        if (isUsable != null && !isUsable(fileInstanceId))
        {
            return false;
        }

        string folderId = file.ParentId;

        while (folderId != null)
        {
            if (!service.TryGetNode(folderId, out FileNode folder) || !folder.IsFolder)
            {
                return false;
            }

            if (folderDefinitions.TryGetValue(folderId, out FolderDefineSO folderDefinition) &&
                folderDefinition != null && definition.CanActivateIn(folderDefinition.folderType))
            {
                return true;
            }
            
            if (!definition.includeSubfolders)
            {
                return false;
            }

            folderId = folder.ParentId;
        }

        return false;
    }
}   