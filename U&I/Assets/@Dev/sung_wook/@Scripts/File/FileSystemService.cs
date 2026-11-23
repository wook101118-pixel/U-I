using System.Collections.Generic;
using System;
using System.Linq;

public class FileSystemService
{
    public const string RootId = "root";

    private readonly Dictionary<string, FileNode> nodeDict = new();
    private readonly Dictionary<string, int> capacityDict = new();

    public delegate bool MoveRule(FileNode file, string targetFolderId);
    private readonly List<MoveRule> moveRules = new();

    public event Action Changed;
    public event Action<string, string> MoveRejectedByRule;

    public void AddMoveRule(MoveRule rule)
    {
        if (rule != null && !moveRules.Contains(rule))
        {
            moveRules.Add(rule);
        }
    }

    public void RemoveMoveRule(MoveRule rule)
    {
        moveRules.Remove(rule);
    }

    public FileSystemService()
    {
        nodeDict.Add(RootId, new FileNode(RootId, "", true, null));
    }
    
    public void AddNode(string nodeId, string name, bool isFolder, string parentFolderId = RootId)
    {
        nodeDict.Add(nodeId, new FileNode(nodeId, name, isFolder, parentFolderId));
        Changed?.Invoke();
    }

    public void SetCapacity(string folderId, int capacity)
    {
        if (capacity > 0)
        {
            capacityDict[folderId] = capacity;
        }
        else
        {
            capacityDict.Remove(folderId);
        }

        Changed?.Invoke();
    }

    public int GetCapacity(string folderId)
    {
        return folderId != null && capacityDict.TryGetValue(folderId, out int capacity) ? capacity : 0;
    }

    public int GetFileCount(string folderId)
    {
        return nodeDict.Values.Count(n => n.ParentId == folderId && !n.IsFolder);
    }

    public int GetTotalFileCount()
    {
        return nodeDict.Values.Count(n => !n.IsFolder);
    }

    public bool IsFull(string folderId)
    {
        int capacity = GetCapacity(folderId);

        return capacity > 0 && GetFileCount(folderId) >= capacity;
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

        return "C > Users > " + string.Join(">", names);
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

        if (!node.IsFolder && IsFull(targetFolderId))
        {
            return false;
        }

        if (!node.IsFolder)
        {
            foreach (var rule in moveRules)
            {
                if (!rule(node, targetFolderId))
                {
                    MoveRejectedByRule?.Invoke(nodeId, targetFolderId);
                    return false;
                }
            }
        }

        nodeDict[nodeId] = new FileNode(node.Id, node.Name, node.IsFolder, targetFolderId);

        Changed?.Invoke();
        return true;
    }
    
    public bool RemoveNode(string nodeId)
    {
        if (!TryGetNode(nodeId, out var node) || node.IsFolder) return false;

        nodeDict.Remove(nodeId);
        Changed?.Invoke();
        return true;
    }

    public void NotifyChanged()
    {
        Changed?.Invoke();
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