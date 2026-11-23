using UnityEngine;
using System;

[CreateAssetMenu(fileName = "FileDefineSO", menuName = "FileSystemData/FileDefineSO")]
public class FileDefineSO : ScriptableObject
{
    public string               defineID;
    public string               fileName;
    public Define.FileType      fileType;
    public Sprite               fileIcon;
    public GameObject           referencePrefab;
    public FileObjectDataSO     worldObjectData;
    public bool                 executable;
    public bool                 isZip;
    public int                  zipCapacity = 3;

    [Header("Activation Rules")] 
    public Define.FolderType[]  activeFolderTypes = Array.Empty<Define.FolderType>();

    public bool                 includeSubfolders = true;

    public static bool IsSameKind(FileDefineSO a, FileDefineSO b)
    {
        if (a == null || b == null) return false;
        if (a == b) return true;

        return !string.IsNullOrEmpty(a.defineID) && a.defineID == b.defineID;
    }

    public bool CanActivateIn(Define.FolderType folderType)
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