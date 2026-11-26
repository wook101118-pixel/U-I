using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class ExplorerFileActions
{
    public struct Settings
    {
        public RectTransform              explorerWindow;
        public sung_wook.WorldFilePickup  worldFilePrefab;
        public FileObjectDataSO           defaultWorldObjectData;
        public string                     pickupFolderId;
        public UacDialog                  uacDialogPrefab;
        public ZipExtractDialog           zipExtractDialogPrefab;
        public RecoveryFolder             recoveryFolder;
        public Transform                  fallbackParent;
    }

    private readonly FileSystemState            state;
    private readonly Func<string, string, bool> moveTo;
    private readonly Settings                   settings;

    private UacDialog          uacDialog;
    private ZipExtractDialog   zipExtractDialog;
    private sung_wook.Player   player;
    private RecoveryFolder     recoveryFolder;

    private FileSystemService Service => state != null ? state.Service : null;

    public bool CanDropToWorld => settings.worldFilePrefab != null;

    public ExplorerFileActions(FileSystemState state, Func<string, string, bool> moveTo, Settings settings)
    {
        this.state      = state;
        this.moveTo     = moveTo;
        this.settings   = settings;
        recoveryFolder  = settings.recoveryFolder;
    }

    #region guaid

    public string KeyName(string fileId)
    {
        var key = state.GetLockKey(fileId);
        return key != null ? key.fileName : ExplorerMessages.DefaultKeyName;
    }

    public void ExplainRejectedMove(string fileId, string folderId)
    {
        var service = Service;
        if (service == null || !service.TryGetNode(fileId, out var node) || node.IsFolder || node.ParentId == folderId) return;

        string message = null;

        if (state.IsLocked(fileId) && !state.IsZip(fileId))           message = ExplorerMessages.LockedHint(KeyName(fileId));
        else if (state.IsCorrupted(fileId) && WorldSlot.Find(folderId) != null) message = ExplorerMessages.CorruptInSlot;
        else if (SkillFileBinding.IsSkillFolder(folderId) && !service.IsFull(folderId)) message = ExplorerMessages.SkillFolderOnly;
        else if (service.IsFull(folderId))                             message = ExplorerMessages.FolderFull;

        if (message != null) sung_wook.ExplorerTooltip.Notify(message);
    }

    #endregion

    #region Pop Form World

    public bool IsOutsideWindow(Vector2 screenPosition, Camera eventCamera)
    {
        if (settings.explorerWindow == null || !CanDropToWorld) return false;

        return !RectTransformUtility.RectangleContainsScreenPoint(settings.explorerWindow, screenPosition, eventCamera);
    }

    public bool DropToWorld(string fileId)
    {
        var service = Service;

        if (service == null || !CanDropToWorld)
        {
            return false;
        }

        if (!service.TryGetNode(fileId, out var node) || node.IsFolder)
        {
            return false;
        }

        if ((state.IsLocked(fileId) && !state.IsZip(fileId)) || !state.FileDefines.TryGetValue(fileId, out var define))
        {
            return false;
        }

        if (player == null)
        {
            player = Object.FindFirstObjectByType<sung_wook.Player>();

            if (player == null)
            {
                return false;
            }
        }

        if (!state.RemoveFile(fileId))
        {
            return false;
        }

        Vector3 origin = player.transform.position + Vector3.up * 0.5f;
        var pickup = Object.Instantiate(settings.worldFilePrefab, origin, Quaternion.identity);

        pickup.name = $"WorldFile_{define.fileName}";
        pickup.Setup(define, fileId, settings.pickupFolderId, state);

        var look = define.worldObjectData != null ? define.worldObjectData : settings.defaultWorldObjectData;
        var fileObject = pickup.GetComponent<FileObjectController>();

        if (fileObject != null && look != null)
        {
            fileObject.SetFileObjectData(look);
        }

        pickup.Toss(origin);

        var playerAnimation = player.GetComponentInChildren<sung_wook.PlayerAnimation>();

        if (playerAnimation != null)
        {
            playerAnimation.PlayFileFire();
        }

        return true;
    }

    #endregion

    #region Unlock / Recovery / Zip

    public bool Unlock(string fileId, string keyFileId)
    {
        if (!state.Unlock(fileId, keyFileId)) return false;

        string name = Service.TryGetNode(fileId, out var node) ? node.Name : fileId;
        sung_wook.ExplorerTooltip.Notify(ExplorerMessages.Unlocked(name));
        return true;
    }

    public string RecoveryFolderId
    {
        get
        {
            if (recoveryFolder == null)
            {
                recoveryFolder = Object.FindFirstObjectByType<RecoveryFolder>();
            }

            return recoveryFolder != null && Service != null && Service.TryGetNode(recoveryFolder.FolderId, out _)
                ? recoveryFolder.FolderId
                : null;
        }
    }

    public bool SendToRecovery(string fileId)
    {
        string recovery = RecoveryFolderId;

        if (recovery == null)
        {
            sung_wook.ExplorerTooltip.Notify(ExplorerMessages.NoRecoveryFolder);
            return false;
        }

        bool moved = moveTo(fileId, recovery);
        if (moved) sung_wook.ExplorerTooltip.Notify(ExplorerMessages.SentToRecovery);
        return moved;
    }

    public bool AddToZip(string fileId, string zipId)
    {
        return state.AddToZip(fileId, zipId);
    }

    public List<string> FindZips(int max)
    {
        var zips = new List<string>();
        foreach (var pair in state.FileDefines)
        {
            if (pair.Value == null || !pair.Value.isZip || !Service.TryGetNode(pair.Key, out _)) continue;

            zips.Add(pair.Key);
            if (zips.Count >= max) break;
        }
        return zips;
    }

    #endregion

    #region Excute (Double Click)

    public bool TryExecute(string fileId)
    {
        var service = Service;
        if (service == null || !service.TryGetNode(fileId, out var node) || node.IsFolder) return false;

        if (state.IsLocked(fileId) && !state.IsZip(fileId))
        {
            sung_wook.ExplorerTooltip.Notify(ExplorerMessages.LockedHint(KeyName(fileId)));
            return false;
        }

        if (state.IsCorrupted(fileId))
        {
            string recovery = RecoveryFolderId;
            if (recovery != null && node.ParentId == recovery)
            {
                sung_wook.ExplorerTooltip.Notify(ExplorerMessages.StillRepairing);
                return false;
            }
            return SendToRecovery(fileId);
        }

        if (state.IsZip(fileId)) return OpenExtractDialog(fileId);

        if (!state.FileDefines.TryGetValue(fileId, out var define) || define == null || !define.executable) return false;
        if (state.IsLocked(fileId) || !state.IsUsable(fileId) || settings.uacDialogPrefab == null) return false;

        if (uacDialog == null) uacDialog = Object.Instantiate(settings.uacDialogPrefab, DialogParent);
        if (uacDialog.IsOpen) return false;

        uacDialog.Show(define.fileName, define.fileIcon, accepted =>
        {
            if (!accepted || !service.TryGetNode(fileId, out _)) return;

            ExecutableTarget.Run(define);
            state.RemoveFile(fileId);
        });
        return true;
    }

    public bool OpenExtractDialog(string zipId)
    {
        if (Service == null || settings.zipExtractDialogPrefab == null || !state.IsZip(zipId)) return false;

        if (zipExtractDialog == null) zipExtractDialog = Object.Instantiate(settings.zipExtractDialogPrefab, DialogParent);
        zipExtractDialog.Show(state, zipId);
        return true;
    }

    #endregion

    #region Dialog Panel

    public Transform DialogParent
    {
        get
        {
            var canvas = settings.explorerWindow != null ? settings.explorerWindow.GetComponentInParent<Canvas>() : null;
            return canvas != null ? canvas.rootCanvas.transform : settings.fallbackParent;
        }
    }

    public void CloseDialogs()
    {
        if (uacDialog != null && uacDialog.IsOpen) uacDialog.Close(false);
    }

    #endregion
}
