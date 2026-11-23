using System.Collections.Generic;
using UnityEngine;

public partial class FileSystemState
{
    private readonly Dictionary<string, List<string>>   zipContents    = new();

    #region Zip

    public bool IsZip(string instanceId)
    {
        return fileDefines != null && fileDefines.TryGetValue(instanceId, out var define) && define != null && define.isZip;
    }

    public IReadOnlyList<string> GetZipContents(string zipId)
    {
        return zipContents.TryGetValue(zipId, out var list) ? list : System.Array.Empty<string>();
    }
    public int GetZipCapacity(string zipId)
    {
        return fileDefines.TryGetValue(zipId, out var define) && define != null ? Mathf.Max(0, define.zipCapacity) : 0;
    }

    public void RegisterZipContent(string zipId, string fileId, FileDefineSO define)
    {
        if (string.IsNullOrEmpty(zipId) || string.IsNullOrEmpty(fileId) || define == null) return;
        if (fileDefines.ContainsKey(fileId)) return;

        fileDefines[fileId] = define;
        AddZipEntry(zipId, fileId);
    }

    public bool AddToZip(string fileId, string zipId)
    {
        if (Service == null || fileId == zipId || !IsZip(zipId) || IsZip(fileId)) return false;
        if (!Service.TryGetNode(zipId, out var zip) || zip.IsFolder) return false;
        if (!Service.TryGetNode(fileId, out var file) || file.IsFolder) return false;
        if (IsLocked(fileId)) return false;

        int capacity = GetZipCapacity(zipId);
        if (capacity > 0 && GetZipContents(zipId).Count >= capacity) return false;

        AddZipEntry(zipId, fileId);
        Service.RemoveNode(fileId);
        return true;
    }

    public bool ExtractZip(string zipId)
    {
        if (Service == null || !IsZip(zipId) || !Service.TryGetNode(zipId, out var zip)) return false;
        if (!zipContents.TryGetValue(zipId, out var contents) || contents.Count == 0) return false;
        if (IsLocked(zipId)) return false;
        if (!HasDriveSpace(contents.Count)) return false;

        string folderId = zip.ParentId;
        int capacity = Service.GetCapacity(folderId);
        if (capacity > 0 && Service.GetFileCount(folderId) + contents.Count > capacity) return false;

        var files = new List<string>(contents);
        contents.Clear();

        foreach (var fileId in files)
        {
            if (Service.TryGetNode(fileId, out _) || !fileDefines.TryGetValue(fileId, out var define)) continue;
            Service.AddNode(fileId, define.fileName, false, folderId);
        }
        return true;
    }

    public string GetExtractBlockReason(string zipId)
    {
        if (Service == null || !IsZip(zipId) || !Service.TryGetNode(zipId, out var zip)) return ExplorerMessages.ZipNotFound;

        int count = GetZipContents(zipId).Count;
        if (count == 0) return ExplorerMessages.ZipEmpty;

        var key = GetLockKey(zipId);
        if (IsLocked(zipId)) return ExplorerMessages.ZipPassword(key != null ? key.fileName : ExplorerMessages.DefaultKeyName);

        int capacity = Service.GetCapacity(zip.ParentId);
        if (capacity > 0 && Service.GetFileCount(zip.ParentId) + count > capacity) return ExplorerMessages.ZipFolderFull;
        if (!HasDriveSpace(count)) return ExplorerMessages.ZipDriveFull;

        return null;
    }

    private void AddZipEntry(string zipId, string fileId)
    {
        if (!zipContents.TryGetValue(zipId, out var list))
        {
            list = new List<string>();
            zipContents[zipId] = list;
        }

        if (!list.Contains(fileId)) list.Add(fileId);
    }

    #endregion
}
