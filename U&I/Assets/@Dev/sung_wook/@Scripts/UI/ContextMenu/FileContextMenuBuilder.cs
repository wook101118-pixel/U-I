using System.Collections.Generic;

public static class FileContextMenuBuilder
{
    private const int MaxZipEntries = 3;

    public static List<ExplorerContextMenu.Option> Build(FileSystemState state, ExplorerFileActions actions, string fileId)
    {
        var options = new List<ExplorerContextMenu.Option>();
        var service = state != null ? state.Service : null;
        if (service == null || actions == null || !service.TryGetNode(fileId, out var node) || node.IsFolder) return options;

        bool isZip   = state.IsZip(fileId);
        bool locked  = state.IsLocked(fileId);
        string key   = actions.KeyName(fileId);
        state.FileDefines.TryGetValue(fileId, out var define);

        if (isZip)
        {
            bool hasFiles = state.GetZipContents(fileId).Count > 0;
            options.Add(new ExplorerContextMenu.Option(ExplorerMessages.MenuExtractAll, hasFiles, () => actions.OpenExtractDialog(fileId)));

            if (locked) options.Add(UnlockOption(state, actions, fileId, ExplorerMessages.MenuUnlockZipWith(key), ExplorerMessages.MenuPasswordNeeded(key)));
        }
        else if (locked)
        {
            options.Add(UnlockOption(state, actions, fileId, ExplorerMessages.MenuUnlockWith(key), ExplorerMessages.MenuLockedNeeded(key)));
        }
        else
        {
            if (define != null && define.executable)
            {
                options.Add(new ExplorerContextMenu.Option(ExplorerMessages.MenuRunAsAdmin, state.IsUsable(fileId), () => actions.TryExecute(fileId)));
            }

            if (state.IsCorrupted(fileId))
            {
                string recovery = actions.RecoveryFolderId;
                bool inside     = recovery != null && node.ParentId == recovery;
                bool canSend    = recovery != null && !inside && !service.IsFull(recovery);
                options.Add(new ExplorerContextMenu.Option(inside ? ExplorerMessages.MenuRepairing : ExplorerMessages.MenuSendToRecovery,
                                                           canSend, () => actions.SendToRecovery(fileId)));
            }

            foreach (var zipId in actions.FindZips(MaxZipEntries))
            {
                if (zipId == fileId) continue;

                int capacity  = state.GetZipCapacity(zipId);
                bool hasRoom  = capacity <= 0 || state.GetZipContents(zipId).Count < capacity;
                string name   = service.TryGetNode(zipId, out var zipNode) ? zipNode.Name : zipId;
                options.Add(new ExplorerContextMenu.Option(ExplorerMessages.MenuPutInZip(name), hasRoom, () => actions.AddToZip(fileId, zipId)));
            }
        }

        if (!locked || isZip)
        {
            options.Add(new ExplorerContextMenu.Option(ExplorerMessages.MenuDropToWorld, actions.CanDropToWorld, () => actions.DropToWorld(fileId)));
        }

        return options;
    }

    private static ExplorerContextMenu.Option UnlockOption(FileSystemState state, ExplorerFileActions actions, string fileId,
                                                           string unlockLabel, string neededLabel)
    {
        string keyId = state.FindKeyFor(fileId);
        return keyId != null
            ? new ExplorerContextMenu.Option(unlockLabel, true, () => actions.Unlock(fileId, keyId))
            : new ExplorerContextMenu.Option(neededLabel, false, null);
    }
}
