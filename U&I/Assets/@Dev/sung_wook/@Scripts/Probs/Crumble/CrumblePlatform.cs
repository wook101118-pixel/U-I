using UnityEngine;

namespace sung_wook
{
    public class CrumblePlatform : MonoBehaviour
    {
        [SerializeField] private BuildingConstruction construction;
        [SerializeField] private SpriteRenderer       visual;
        [SerializeField] private float                crumbleDelay = 1f;
        [SerializeField] private int                  requiredWeight = 1;
        [SerializeField] private float                topCheckHeight = 0.2f;
        [SerializeField] private Color                warningColor = new(1f, 0.55f, 0.55f, 1f);
        [SerializeField] private float                flickerSpeed = 18f;

        private float _timer = -1f;
        private Color _baseColor = Color.white;

        public bool IsCrumbling => _timer >= 0f;

        private void Awake()
        {
            if (construction == null) construction = GetComponent<BuildingConstruction>();
            if (visual == null)       visual       = GetComponent<SpriteRenderer>();
            if (visual != null)       _baseColor   = visual.color;

            if (construction != null) construction.Built += ResetCrumble;
        }

        private void OnDestroy()
        {
            if (construction != null) construction.Built -= ResetCrumble;
        }

        private void OnDisable()
        {
            ResetCrumble();
        }

        private void FixedUpdate()
        {
            if (construction == null || !construction.IsBuilt || construction.IsAnimating) return;

            if (_timer < 0f && IsSteppedOn()) _timer = 0f;
            if (_timer < 0f) return;

            _timer += Time.fixedDeltaTime;

            if (visual != null)
            {
                float t = Mathf.Clamp01(_timer / crumbleDelay);
                bool  on = Mathf.Sin(_timer * flickerSpeed * (1f + t * 2f)) > 0f;
                visual.color = on ? warningColor : _baseColor;
            }

            if (_timer >= crumbleDelay)
            {
                ResetVisual();
                _timer = -1f;
                construction.Demolish();
            }
        }

        private bool IsSteppedOn()
        {
            if (!construction.TryGetBounds(out var bounds)) return false;

            var center = new Vector3(bounds.center.x, bounds.max.y + topCheckHeight * 0.5f);
            var size   = new Vector3(Mathf.Max(0.01f, bounds.size.x - 0.1f), topCheckHeight);
            return WeightProviders.GetWeightIn(new Bounds(center, size)) >= requiredWeight;
        }

        private void ResetCrumble()
        {
            _timer = -1f;
            ResetVisual();
        }

        private void ResetVisual()
        {
            if (visual != null) visual.color = _baseColor;
        }
    }
}
