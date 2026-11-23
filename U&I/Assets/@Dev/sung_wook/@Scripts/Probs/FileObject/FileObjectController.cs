using UnityEngine;

public class FileObjectController : MonoBehaviour
{
    [SerializeField]
    private FileObjectDataSO fileObjectData;

    public FileObjectAnimation Animation { get; private set; }

    private bool inItialized = false;

    private void Awake()
    {
        ConfigureComponent();

        if (inItialized)
        {
            Animation.SetupFileObjectData(fileObjectData);
        }
    }

    public FileObjectDataSO FileObjectData => fileObjectData;

    public void SetFileObjectData(FileObjectDataSO data)
    {
        if (data == null) return;

        fileObjectData = data;
        ConfigureComponent();
        if (Animation != null) Animation.SetupFileObjectData(data);
    }

    private void Update()
    {
        
    }

    private void ConfigureComponent()
    {
        if (!inItialized)
        {
            Animation = GetComponentInChildren<FileObjectAnimation>();

            inItialized = true;
        }
    }
}
