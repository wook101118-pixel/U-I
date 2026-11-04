using System.Collections.Generic;
using System;
using System.Linq;

public class FileSystemService
{
    public const string RootId = "root";

    private readonly Dictionary<string, FileNode> nodeDict = new();

    public event Action Changed;

    public FileSystemService()
    {
        nodeDict.Add(RootId, new FileNode(RootId, "", true, null));
    }
    
    public void AddNode(string nodeId, string name, bool isFolder, string parentFolderId = RootId)
    {
        nodeDict.Add(nodeId, new FileNode(nodeId, name, isFolder, parentFolderId));
        Changed?.Invoke();
    }
    
    public string GetPath(string nodeId)
    {
        var node = nodeDict[nodeId];
        var names = new Stack<string>();

        while (node.ParentId != null)
        {
            names.Push(node.Name);
            node = nodeDict[node.ParentId];
        }

        return "/" + string.Join("/", names);
    }
    
    public IReadOnlyList<FileNode> GetChildren(string folderId)
    {
        var folder = nodeDict[folderId];

        return nodeDict.Values.Where(n => n.ParentId == folderId).ToList();
    }
    
    public bool Move(string nodeId, string targetFolderId)
    {
        if (string.IsNullOrEmpty(nodeId) || string.IsNullOrEmpty(targetFolderId))
        {
            return false;
        }

        if (!nodeDict.TryGetValue(nodeId, out var node) || !nodeDict.TryGetValue(targetFolderId, out var target) || !target.IsFolder)
        {
            return false;
        }
        
        if (nodeId == RootId || nodeId == targetFolderId)
        {
            return false;
        }
        
        if (IsInside(targetFolderId, nodeId))
        {
            return false;
        }
        
        if (node.ParentId == targetFolderId)
        {
            return true;
        }

        bool duplicateName = nodeDict.Values.Any(n => n.ParentId == targetFolderId && n.Name == node.Name);

        if (duplicateName)
        {
            return false;
        }
        
        nodeDict[nodeId] = new FileNode(node.Id, node.Name, node.IsFolder, targetFolderId);

        Changed?.Invoke();
        return true;
    }
    
    public bool TryGetNode(string nodeId, out FileNode node)
    {
        node = null;

        return !string.IsNullOrEmpty(nodeId) && nodeDict.TryGetValue(nodeId, out node);
    }

    
    public bool IsInside(string nodeId, string folderId)
    {
        if (string.IsNullOrEmpty(nodeId) || string.IsNullOrEmpty(folderId))
        {
            return false;
        }

        if (!nodeDict.TryGetValue(nodeId, out var node) || 
            !nodeDict.TryGetValue(folderId, out var folder) || !folder.IsFolder)
        {
            return false;
        }

        while (node.ParentId != null)
        {
            if (node.ParentId == folderId)
            {
                return true;
            }

            node = nodeDict[node.ParentId];
        }

        return false;
    }
}