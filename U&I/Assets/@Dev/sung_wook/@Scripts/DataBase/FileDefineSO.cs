using UnityEngine;
using System;

[CreateAssetMenu(fileName = "FileDefineSO", menuName = "SO/FileDefineSO")]
public class FileDefineSO : ScriptableObject
{
    public string        defineID;
    public string        fileName;
    public FileType      fileType;
    public Sprite        fileIcon;
    public GameObject    referencePrefab;

    [Header("Activation Rules")] 
    public FolderType[]  activeFolderTypes = Array.Empty<FolderType>();

    public bool          includeSubfolders = true;

    public bool          CanActivateIn(FolderType folderType)
    {
        if (activeFolderTypes == null)
        {
            return false;
        }

        foreach (var allowedType in activeFolderTypes)
        {
            if (allowedType == folderType)
            {
                return true;
            }
        }

        return false;
    }
}
