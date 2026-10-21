using UnityEngine;

namespace seung_jun
{
    [CreateAssetMenu(fileName = "ShaderGraphHashDataSO", menuName = "SO/ShaderGraphHashDataSO", order = 0)]
    public class ShaderGraphHashDataSO : AbstractHashDataSO
    {
        protected override void OnValidate()
        {
            base.OnValidate();
            HashValue = Shader.PropertyToID(AssetName);
        }
    }
}