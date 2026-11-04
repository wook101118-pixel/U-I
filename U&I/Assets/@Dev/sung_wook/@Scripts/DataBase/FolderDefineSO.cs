using UnityEngine;


[CreateAssetMenu(fileName = "FolderDefineSO", menuName = "SO/FolderDefineSO", order = 0)]
public class FolderDefineSO : ScriptableObject
{
    public string folderName;
    public FolderType folderType;
    public Sprite folderIcon;
}