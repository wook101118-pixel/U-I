using UnityEngine;

public abstract class Buildable : MonoBehaviour
{
    public abstract bool IsBuilt               { get; }
    public abstract bool PreviewWhenDemolished { get; set; }

    public abstract void SetBuilt(bool built);
    public abstract bool TryGetBounds(out Bounds bounds);
}
