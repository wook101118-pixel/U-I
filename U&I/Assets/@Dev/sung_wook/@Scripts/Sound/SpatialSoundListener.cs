using UnityEngine;

namespace sung_wook
{
    public class SpatialSoundListener : MonoBehaviour
    {
        public static SpatialSoundListener Current { get; private set; }

        private void OnEnable()
        {
            Current = this;
        }

        private void OnDisable()
        {
            if (Current == this) Current = null;
        }
    }
}
