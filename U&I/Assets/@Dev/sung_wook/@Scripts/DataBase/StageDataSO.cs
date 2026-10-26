using UnityEngine;

[CreateAssetMenu(fileName = "StageDataSO", menuName = "SO/StageDataSO")]
public class StageDataSO : ScriptableObject
{
    [SerializeField]
    private Vector2 cameraMinLimit;
    [SerializeField]
    private Vector2 cameraMaxLimit;
    
    public Vector2 CameraMinLimit => cameraMinLimit;
    public Vector2 CameraMaxLimit => cameraMaxLimit;
}
