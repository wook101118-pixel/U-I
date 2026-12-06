using UnityEngine;

namespace sung_wook
{
    [CreateAssetMenu(fileName = "SpatialSoundProfile", menuName = "Game/Spatial Sound Profile")]
    public class SpatialSoundProfile : ScriptableObject
    {
        private const int   TableSize = 128;
        private const float OpenCutoff = 22000f;

        [SerializeField] private SfxId          sfx                = SfxId.Laser;
        [SerializeField] private bool           loop               = true;
        [SerializeField] private float          volume             = 1f;
        [SerializeField] private float          fullVolumeDistance = 2f;
        [SerializeField] private float          maxDistance        = 16f;
        [SerializeField] private AnimationCurve falloff            = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
        [SerializeField] private LayerMask      excludedLayers     = (1 << 1) | (1 << 2) | (1 << 4) | (1 << 5) | (1 << 7) | (1 << 9);
        [SerializeField] private float          occludedVolume     = 0.2f;
        [SerializeField] private float          occludedCutoff     = 1200f;
        [SerializeField] private float          stereoWidth        = 0.6f;
        [SerializeField] private float          sampleSpacing      = 1.5f;
        [SerializeField] private int            maxSamples         = 5;
        [SerializeField] private float          occlusionInterval  = 0.1f;
        [SerializeField] private float          fadeSpeed          = 8f;

        private float[]         gainTable;
        private float           minSqr;
        private float           maxSqr;
        private float           tableScale;
        private ContactFilter2D occluderFilter;

        public int             Sfx                => (int)sfx;
        public bool            Loop               => loop;
        public float           Volume             => volume;
        public float           FullVolumeDistance => fullVolumeDistance;
        public float           MaxDistance        => maxDistance;
        public float           MaxDistanceSqr     { get { EnsureBaked(); return maxSqr; } }
        public float           SampleSpacing      => sampleSpacing;
        public int             MaxSamples         => maxSamples;
        public float           OcclusionInterval  => occlusionInterval;
        public float           FadeSpeed          => fadeSpeed;
        public ContactFilter2D OccluderFilter     { get { EnsureBaked(); return occluderFilter; } }

        private void OnEnable()
        {
            Bake();
        }

        private void OnValidate()
        {
            volume             = Mathf.Max(0f, volume);
            fullVolumeDistance = Mathf.Max(0f, fullVolumeDistance);
            maxDistance        = Mathf.Max(fullVolumeDistance + 0.01f, maxDistance);
            occludedVolume     = Mathf.Clamp01(occludedVolume);
            occludedCutoff     = Mathf.Clamp(occludedCutoff, 10f, OpenCutoff);
            stereoWidth        = Mathf.Clamp01(stereoWidth);
            sampleSpacing      = Mathf.Max(0.1f, sampleSpacing);
            maxSamples         = Mathf.Max(1, maxSamples);
            occlusionInterval  = Mathf.Max(0f, occlusionInterval);
            fadeSpeed          = Mathf.Max(0.01f, fadeSpeed);
            Bake();
        }

        public void Bake()
        {
            minSqr     = fullVolumeDistance * fullVolumeDistance;
            maxSqr     = maxDistance * maxDistance;
            tableScale = (TableSize - 1) / Mathf.Max(0.0001f, maxSqr - minSqr);

            gainTable ??= new float[TableSize];

            float span = Mathf.Max(0.0001f, maxDistance - fullVolumeDistance);

            for (int i = 0; i < TableSize; i++)
            {
                float distance = Mathf.Sqrt(Mathf.Lerp(minSqr, maxSqr, i / (float)(TableSize - 1)));
                gainTable[i] = Mathf.Clamp01(falloff.Evaluate((distance - fullVolumeDistance) / span));
            }

            gainTable[TableSize - 1] = 0f;

            occluderFilter = new ContactFilter2D
            {
                useTriggers  = false,
                useLayerMask = true,
                layerMask    = ~excludedLayers.value
            };
        }

        public float GainAtSqr(float distanceSqr)
        {
            EnsureBaked();

            if (!(distanceSqr < maxSqr)) return 0f;
            if (distanceSqr <= minSqr) return gainTable[0];

            float position = (distanceSqr - minSqr) * tableScale;
            int   index    = Mathf.Min((int)position, TableSize - 2);

            return Mathf.Lerp(gainTable[index], gainTable[index + 1], position - index);
        }

        public float OcclusionGain(float visibility)
        {
            return Mathf.Lerp(occludedVolume, 1f, visibility);
        }

        public float CutoffFor(float visibility)
        {
            return Mathf.Lerp(occludedCutoff, OpenCutoff, visibility * visibility);
        }

        public float PanFor(float offsetX)
        {
            return Mathf.Clamp(offsetX / maxDistance * 2f, -1f, 1f) * stereoWidth;
        }

        public float DistanceForGain(float gain)
        {
            const int steps = 64;

            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                if (falloff.Evaluate(t) <= gain) return Mathf.Lerp(fullVolumeDistance, maxDistance, t);
            }

            return maxDistance;
        }

        private void EnsureBaked()
        {
            if (gainTable == null) Bake();
        }
    }
}
