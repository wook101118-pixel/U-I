using UnityEngine;

[CreateAssetMenu(fileName = "StageDataSO", menuName = "GameData/StageDataSO")]
public class StageDataSO : ScriptableObject
{
    public FilePlacement[]   fileDefines;
    public FolderPlacement[] folderDefines;
    public int               driveCapacity;
}
