using UnityEngine;
using UnityEngine.Events;

public class FileConditionBinding : MonoBehaviour
{
    [SerializeField]
    private FileSystemState          state;
    [SerializeField]
    private string                   fileInstanceId;

    [SerializeField]
    private UnityEvent<bool>         onConditionChanged = new();

    private FileSystemService        service;
    private FileActivationEvaluator  evaluator;

    private bool                     hasValue;
    private bool                     lastValue;
    
    private void OnEnable()
    {
        if (evaluator != null)
        {
            SubscribeAndRefresh();
        }
    }
    
    private void Start()
    {
        if (state == null || !state.IsInitialized)
        {
            enabled = false;
            return;
        }

        var candidate = state.Service;

        if (!candidate.TryGetNode(fileInstanceId, out var node) || node.IsFolder)
        {
            enabled = false;
            return;
        }

        service = candidate;

        evaluator = new FileActivationEvaluator(service, state.FileDefines, state.FolderDefines, state.IsUsable);

        SubscribeAndRefresh();
    }
    
    private void OnDisable()
    {
        if (service != null)
        {
            service.Changed -= Refresh;
        }
    }

    private void SubscribeAndRefresh()
    {
        service.Changed -= Refresh;
        service.Changed += Refresh;
        
        hasValue = false;
        Refresh();
    }

    private void Refresh()
    {
        bool currentValue = evaluator.Evaluate(fileInstanceId);

        if (hasValue && currentValue == lastValue)
        {
            return;
        }

        hasValue = true;
        lastValue = currentValue;

        onConditionChanged.Invoke(currentValue);
    }
}