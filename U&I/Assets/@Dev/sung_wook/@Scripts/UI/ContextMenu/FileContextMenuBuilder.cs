using System.Collections.Generic;

public static class FileContextMenuBuilder
{
    public static List<ExplorerContextMenu.Option> Build(FileSystemState state, ExplorerFileActions actions, string fileId)
    {
        var options = new List<ExplorerContextMenu.Option>();
        var service = state != null ? state.Service : null;
        if (service == null || actions == null || !service.TryGetNode(fileId, out var node) || node.IsFolder) return options;

        options.Add(new ExplorerContextMenu.Option(ExplorerMessages.MenuDropToWorld, actions.CanDropToWorld, () => actions.DropToWorld(fileId)));

        return options;
    }
}
