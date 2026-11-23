using System.Collections.Generic;
using UnityEngine;

public partial class FileSystemState
{
    private readonly HashSet<string>                    corruptedFiles = new();
    private readonly Dictionary<string, float>          repairProgress = new();
    private readonly Dictionary<string, FileDefineSO>   lockKeys       = new();
    private readonly HashSet<string>                    unlockedFiles  = new();

    #region File Status

    public void SetStatus(string instanceId, bool corrupted, FileDefineSO lockKey)
    {
        if (string.IsNullOrEmpty(instanceId)) return;

        if (corrupted) corruptedFiles.Add(instanceId);
        else           corruptedFiles.Remove(instanceId);

        if (lockKey != null) lockKeys[instanceId] = lockKey;
        else                 lockKeys.Remove(instanceId);
    }

    public bool IsCorrupted(string instanceId) => corruptedFiles.Contains(instanceId);

    public bool IsUsable(string instanceId) => !IsCorrupted(instanceId);

    public void SetCorrupted(string instanceId, bool corrupted)
    {
        bool changed = corrupted ? corruptedFiles.Add(instanceId) : corruptedFiles.Remove(instanceId);
        if (!corrupted) repairProgress.Remove(instanceId);

        if (changed) Service?.NotifyChanged();
    }

    public float GetRepairProgress(string instanceId)
    {
        return repairProgress.TryGetValue(instanceId, out float value) ? value : 0f;
    }

    public void SetRepairProgress(string instanceId, float progress)
    {
        if (progress <= 0f) repairProgress.Remove(instanceId);
        else                repairProgress[instanceId] = Mathf.Clamp01(progress);
    }

    public FileDefineSO GetLockKey(string instanceId)
    {
        return lockKeys.TryGetValue(instanceId, out var key) ? key : null;
    }

    public bool IsLocked(string instanceId)
    {
        return GetLockKey(instanceId) != null && !unlockedFiles.Contains(instanceId);
    }

    public string FindKeyFor(string instanceId)
    {
        var key = GetLockKey(instanceId);
        if (key == null || Service == null) return null;

        foreach (var pair in fileDefines)
        {
            if (FileDefineSO.IsSameKind(pair.Value, key) && Service.TryGetNode(pair.Key, out var node) && !node.IsFolder) return pair.Key;
        }
        return null;
    }

    public bool CanUnlockWith(string instanceId, string keyFileId)
    {
        return IsLocked(instanceId) && Service != null && Service.TryGetNode(keyFileId, out _) &&
               fileDefines.TryGetValue(keyFileId, out var define) && FileDefineSO.IsSameKind(define, GetLockKey(instanceId));
    }

    public bool Unlock(string instanceId, string keyFileId)
    {
        if (!CanUnlockWith(instanceId, keyFileId)) return false;

        unlockedFiles.Add(instanceId);
        Service.NotifyChanged();
        return true;
    }

    public bool HasFileOf(FileDefineSO define)
    {
        if (Service == null || define == null) return false;

        foreach (var pair in fileDefines)
        {
            if (!FileDefineSO.IsSameKind(pair.Value, define)) continue;
            if (Service.TryGetNode(pair.Key, out var node) && !node.IsFolder) return true;
        }
        return false;
    }

    #endregion
}
