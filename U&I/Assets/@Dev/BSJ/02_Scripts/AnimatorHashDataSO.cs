using UnityEngine;

namespace seung_jun
{
    [CreateAssetMenu(fileName = "AnimatorHashDataSO", menuName = "SO/AnimatorHashDataSO", order = 0)]
    public class AnimatorHashDataSO : AbstractHashDataSO
    {
        protected override void OnValidate()
        {
            base.OnValidate();
            HashValue = Animator.StringToHash(AssetName);
        }
    }
}