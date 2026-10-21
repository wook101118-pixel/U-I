using UnityEngine;

namespace seung_jun
{
    public abstract class AbstractHashDataSO : ScriptableObject
    {
        [field: SerializeField] public string AssetName { get; protected set; }
        [field: SerializeField] public int    HashValue { get; protected set; }

        protected virtual void OnValidate()
        {
            if (string.IsNullOrEmpty(AssetName))
            {
                return;
            }
        }
    }
}