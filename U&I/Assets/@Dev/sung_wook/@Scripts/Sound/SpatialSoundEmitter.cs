using UnityEngine;

namespace sung_wook
{
    public class SpatialSoundEmitter : MonoBehaviour
    {
        [SerializeField] private SpatialSoundProfile profile;
        [SerializeField] private Vector2             localStart;
        [SerializeField] private Vector2             localEnd;
        [SerializeField] private bool                playOnEnable = true;

        private Matrix4x4 bakedMatrix;
        private Vector2   worldStart;
        private Vector2   worldEnd;
        private Vector2   segment;
        private float     inverseLengthSqr;
        private Vector2[] samples;
        private bool[]    sampleClear;
        private int       sampleCount;
        private bool      baked;
        private bool      registered;

        public SpatialSoundProfile Profile     => profile;
        public int                 SampleCount => sampleCount;
        public float               Visibility  { get; set; } = 1f;
        public float               NextOcclusionCheck { get; set; }
        public bool                InRange     { get; set; }

        private void OnEnable()
        {
            Bake();
            if (playOnEnable) Play();
        }

        private void OnDisable()
        {
            Stop();
        }

        private void OnValidate()
        {
            baked = false;
        }

        private void Reset()
        {
            FitToCollider();
        }

        public void Play()
        {
            if (profile == null) return;

            if (profile.Loop)
            {
                if (registered) return;

                registered = true;
                SpatialSoundSystem.Instance.Register(this);
            }
            else
            {
                SpatialSoundSystem.Instance.PlayOneShot(this);
            }
        }

        public void Stop()
        {
            if (!registered) return;

            registered = false;
            if (SpatialSoundSystem.HasInstance) SpatialSoundSystem.Instance.Unregister(this);
        }

        public void SetProfile(SpatialSoundProfile value)
        {
            bool wasPlaying = registered;

            Stop();
            profile = value;
            baked   = false;

            if (wasPlaying && isActiveAndEnabled) Play();
        }

        public void Refresh()
        {
            if (!baked || transform.localToWorldMatrix != bakedMatrix) Bake();
        }

        public void Bake()
        {
            bakedMatrix = transform.localToWorldMatrix;
            worldStart  = transform.TransformPoint(localStart);
            worldEnd    = transform.TransformPoint(localEnd);
            segment     = worldEnd - worldStart;

            float lengthSqr = segment.sqrMagnitude;
            inverseLengthSqr = lengthSqr > 0.000001f ? 1f / lengthSqr : 0f;

            int capacity = profile != null ? profile.MaxSamples : 1;
            float spacing = profile != null ? profile.SampleSpacing : 1f;

            sampleCount = inverseLengthSqr > 0f
                ? Mathf.Clamp(Mathf.CeilToInt(Mathf.Sqrt(lengthSqr) / spacing) + 1, 2, Mathf.Max(2, capacity))
                : 1;

            if (samples == null || samples.Length < sampleCount)
            {
                samples     = new Vector2[sampleCount];
                sampleClear = new bool[sampleCount];
            }

            for (int i = 0; i < sampleCount; i++)
            {
                float t = sampleCount > 1 ? i / (float)(sampleCount - 1) : 0f;
                samples[i]     = worldStart + segment * t;
                sampleClear[i] = true;
            }

            baked = true;
        }

        public Vector2 ClosestPoint(Vector2 point)
        {
            if (inverseLengthSqr <= 0f) return worldStart;

            float t = Mathf.Clamp01(Vector2.Dot(point - worldStart, segment) * inverseLengthSqr);
            return worldStart + segment * t;
        }

        public Vector2 GetSample(int index)
        {
            return samples[index];
        }

        public void SetSampleClear(int index, bool clear)
        {
            sampleClear[index] = clear;
        }

        private void FitToCollider()
        {
            if (!TryGetComponent(out BoxCollider2D box))
            {
                localStart = Vector2.zero;
                localEnd   = Vector2.zero;
                return;
            }

            Vector2 half = box.size * 0.5f;
            Vector2 axis = half.y >= half.x ? new Vector2(0f, half.y - half.x) : new Vector2(half.x - half.y, 0f);

            localStart = box.offset - axis;
            localEnd   = box.offset + axis;
        }

        private void OnDrawGizmos()
        {
            DrawRange(false);
        }

        private void OnDrawGizmosSelected()
        {
            DrawRange(true);
        }

        private void DrawRange(bool selected)
        {
            if (profile == null) return;

            Vector3 start = transform.TransformPoint(localStart);
            Vector3 end   = transform.TransformPoint(localEnd);

            Gizmos.color = new Color(1f, 0.55f, 0.1f, selected ? 0.9f : 0.2f);
            DrawCapsule(start, end, profile.MaxDistance);

            if (!selected) return;

            Gizmos.color = new Color(1f, 0.9f, 0.2f, 0.9f);
            DrawCapsule(start, end, profile.FullVolumeDistance);

            Gizmos.color = new Color(1f, 0.75f, 0.15f, 0.5f);
            DrawCapsule(start, end, profile.DistanceForGain(0.5f));

            Gizmos.color = new Color(1f, 0.65f, 0.1f, 0.3f);
            DrawCapsule(start, end, profile.DistanceForGain(0.2f));

            Gizmos.color = Color.white;
            Gizmos.DrawLine(start, end);

            if (!Application.isPlaying || !baked || !SpatialSoundSystem.HasInstance) return;
            if (!SpatialSoundSystem.Instance.TryGetListener(out Vector2 ear)) return;

            for (int i = 0; i < sampleCount; i++)
            {
                Gizmos.color = sampleClear[i] ? new Color(0.3f, 1f, 0.4f, 0.8f) : new Color(1f, 0.25f, 0.25f, 0.8f);
                Gizmos.DrawLine(new Vector3(ear.x, ear.y, start.z), new Vector3(samples[i].x, samples[i].y, start.z));
                Gizmos.DrawWireSphere(new Vector3(samples[i].x, samples[i].y, start.z), 0.12f);
            }
        }

        private static void DrawCapsule(Vector3 start, Vector3 end, float radius)
        {
            const int arcSteps = 24;

            Vector3 axis = end - start;
            Vector3 dir  = axis.sqrMagnitude > 0.000001f ? axis.normalized : Vector3.up;
            Vector3 side = new Vector3(-dir.y, dir.x, 0f);

            if (axis.sqrMagnitude > 0.000001f)
            {
                Gizmos.DrawLine(start + side * radius, end + side * radius);
                Gizmos.DrawLine(start - side * radius, end - side * radius);
            }

            DrawArc(end, side, dir, radius, arcSteps);
            DrawArc(start, -side, -dir, radius, arcSteps);
        }

        private static void DrawArc(Vector3 center, Vector3 from, Vector3 bulge, float radius, int steps)
        {
            Vector3 previous = center + from * radius;

            for (int i = 1; i <= steps; i++)
            {
                float   angle = Mathf.PI * i / steps;
                Vector3 next  = center + (from * Mathf.Cos(angle) + bulge * Mathf.Sin(angle)) * radius;
                Gizmos.DrawLine(previous, next);
                previous = next;
            }
        }
    }
}
