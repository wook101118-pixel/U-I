using UnityEngine;
using static Define;

public class FileObjectAnimation : MonoBehaviour
{
    private FileObjectDataSO fileObjectDataSO;

    private Animator animator;
    private bool inItialized = false;

    private void Awake()
    {
        ConfigureComponent();
    }

    private void Start()
    {
        ApplyController();
    }

    private void ApplyController()
    {
        if (inItialized && animator != null && fileObjectDataSO != null)
        {
            animator.runtimeAnimatorController = fileObjectDataSO.fileObjectAnimatorContoller;
        }
    }

    private void ConfigureComponent()
    {
        if (!inItialized)
        {
            animator = GetComponent<Animator>();

            inItialized = true;
        }
    }

    public void SetupFileObjectData(FileObjectDataSO fileObjectDataSO)
    {
        this.fileObjectDataSO = fileObjectDataSO;

        ConfigureComponent();
        ApplyController();
    }
}
