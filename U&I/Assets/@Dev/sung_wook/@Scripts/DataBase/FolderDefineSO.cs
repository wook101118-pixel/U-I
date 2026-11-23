using UnityEngine;


[CreateAssetMenu(fileName = "FolderDefineSO", menuName = "FolderSystemData/FolderDefineSO", order = 0)]
public class FolderDefineSO : ScriptableObject
{
    public string folderName;
    public Define.FolderType folderType;
    public Sprite folderIcon;
}