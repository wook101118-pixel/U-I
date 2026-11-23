using UnityEngine;

[CreateAssetMenu(fileName = "FileObjectDataSO", menuName = "ProbData/FileObjectDataSO")]
public class FileObjectDataSO : ScriptableObject
{
    public Define.FileObjectType    fileObjectType;
    public Define.FileObjectColor   fileObjectColor;
    public RuntimeAnimatorController fileObjectAnimatorContoller;
    public string                   fileObjectName;
    [TextArea(3, 5)]
    public string                   fileObjectDesc;
}
