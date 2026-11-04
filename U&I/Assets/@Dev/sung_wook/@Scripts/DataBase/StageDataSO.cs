using UnityEngine;

[CreateAssetMenu(fileName = "StageDataSO", menuName = "SO/StageDataSO")]
public class StageDataSO : ScriptableObject
{
    public FilePlacement[]  fileDefines;
    public FolderPlacement[] folderDefines;
}
