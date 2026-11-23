public class FileNode
{
    public string  Id       { get; }
    public string  Name     { get; }
    public bool    IsFolder { get; }
    public string  ParentId { get; }

    public FileNode(string id, string name, bool isFolder, string parentId)
    {
        Id       = id;
        Name     = name;
        IsFolder = isFolder;
        ParentId = parentId;
    }
}