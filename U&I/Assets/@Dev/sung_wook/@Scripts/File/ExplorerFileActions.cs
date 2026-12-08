using UnityEngine;
using Object = UnityEngine.Object;

public class ExplorerFileActions
{
    public struct Settings
    {
        public RectTransform                          explorerWindow;
        public sung_wook.WorldFilePickup    worldFilePrefab;
        public FileObjectDataSO                    defaultWorldObjectData;
        public string                                        pickupFolderId;
        public Transform                                 fallbackParent;
    }

    private readonly FileSystemState            state;
    private readonly Settings                   settings;

    private sung_wook.Player   player;

    private FileSystemService Service => state != null ? state.Service : null;

    public bool CanDropToWorld => settings.worldFilePrefab != null;

    public ExplorerFileActions(FileSystemState state, Settings settings)
    {
        this.state      = state;
        this.settings   = settings;
    }

    #region guaid

    public void ExplainRejectedMove(string fileId, string folderId)
    {
        var service = Service;
        if (service == null || !service.TryGetNode(fileId, out var node) || node.IsFolder || node.ParentId == folderId) return;

        string message = null;
        var    slot    = WorldSlot.Find(folderId);

        if (SkillFileBinding.IsSkillFolder(folderId))                  message = ExplorerMessages.SkillFolderOnly;
        else if (slot != null && state.FileDefines.TryGetValue(fileId, out var define) && slot.IsPlaceBlocked(define)) message = ExplorerMessages.SlotBlocked;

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

        if (!state.FileDefines.TryGetValue(fileId, out var define))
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
        SoundManager.Instance.PlaySFX((int)SfxId.FileEject);

        var playerAnimation = player.GetComponentInChildren<sung_wook.PlayerAnimation>();

        if (playerAnimation != null)
        {
            playerAnimation.PlayFileFire();
        }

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

    #endregion
}
