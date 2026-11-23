using UnityEngine;

public interface IConstructionFrontEffect
{
    void Begin(Renderer reference);

    void SetFront(Vector3 worldPosition);
    void End(Bounds area);
}
