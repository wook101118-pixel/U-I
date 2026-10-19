using UnityEngine;

namespace sung_wook
{
    [CreateAssetMenu(fileName = "AnimatorHashDataSO", menuName = "SO/AnimatorHashDataSO", order = 0)]
    public class AnimatorHashDataSO : ScriptableObject
    {
        [field: SerializeField] public string AssetName { get; private set; }
        [field: SerializeField] public int HashValue { get; private set; }

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(AssetName)) return;
            
            HashValue = Animator.StringToHash(AssetName);
        }
    }
}