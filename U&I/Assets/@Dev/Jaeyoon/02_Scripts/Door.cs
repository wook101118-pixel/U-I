using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private float openHeight=3f;
    [SerializeField] private float smoothTime=0.3f;
    private Vector3 closedPosition;
    private Vector3 openPosition;
    private Vector3 velocity;
    [SerializeField]private bool isOpen;
    private void Awake()
    {
        closedPosition=transform.position;
        openPosition=closedPosition+Vector3.up*openHeight;
    }
    private void Update()
    {
        Vector3 target=isOpen ? openPosition : closedPosition;

        transform.position=Vector3.SmoothDamp(
            transform.position,
            target,
            ref velocity,
            smoothTime
        );
    }
    public void SetOpen(bool value)
    {
        isOpen=value;
    }
}