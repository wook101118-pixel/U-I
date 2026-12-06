using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace sung_wook
{
    [RequireComponent(typeof(Tilemap), typeof(TilemapRenderer))]
    public class ToxicLake : MonoBehaviour
    {
        private static readonly int      SurfaceYId      = Shader.PropertyToID("_SurfaceY");
        private static readonly int      PixelsPerUnitId = Shader.PropertyToID("_PixelsPerUnit");
        private static readonly int      AmplitudeId     = Shader.PropertyToID("_WaveAmplitude");
        private static readonly int      WaveLengthId    = Shader.PropertyToID("_WaveLength");
        private static readonly int      WaveSpeedId     = Shader.PropertyToID("_WaveSpeed");

        [SerializeField]
        private float                    captureTime = 0.5f;
        [SerializeField]
        private float                    deathDelay = 2f;
        [SerializeField]
        private float                    fadeTime = 0.6f;
        [SerializeField]
        private float                    fadedAlpha = 0.35f;
        [SerializeField]
        private float                    sinkDamping = 6f;
        [SerializeField]
        private float                    contactInset = 0.05f;

        private Tilemap                  tilemap;
        private Material                 material;
        private Player                   player;
        private Collider2D               playerBody;
        private float                    stayTime;
        private int                      topRow;
        private float                    startAlpha;

        public float                     SurfaceY   { get; private set; }
        public bool                      IsCapturing { get; private set; }
        public float                     StayTime   => stayTime;
        public float                     Alpha      => tilemap != null ? tilemap.color.a : 1f;

        private void Awake()
        {
            tilemap  = GetComponent<Tilemap>();
            material = GetComponent<TilemapRenderer>().material;

            tilemap.CompressBounds();
            topRow   = tilemap.cellBounds.yMax - 1;
            SurfaceY = tilemap.CellToWorld(new Vector3Int(0, topRow + 1, 0)).y;

            material.SetFloat(SurfaceYId, SurfaceY);

            startAlpha = tilemap.color.a;
        }

        private void OnDestroy()
        {
            if (material != null) Destroy(material);
        }

        private void Start()
        {
            player = FindFirstObjectByType<Player>();

            if (player != null)
            {
                playerBody = player.GetComponent<Collider2D>();
            }
        }

        private void FixedUpdate()
        {
            if (IsCapturing || playerBody == null || player.IsDead) return;
            if (player.Linker != null && player.Linker.IsLinking) return;

            if (!Overlaps(playerBody.bounds))
            {
                stayTime = 0f;
                return;
            }

            stayTime += Time.fixedDeltaTime;

            if (stayTime >= captureTime)
            {
                StartCoroutine(Capture());
            }
        }

        public bool Covers(float x)
        {
            return tilemap.HasTile(tilemap.WorldToCell(new Vector3(x, SurfaceY - 0.5f, 0f)));
        }

        public float SurfaceAt(float x)
        {
            float ppu       = material.GetFloat(PixelsPerUnitId);
            float amplitude = material.GetFloat(AmplitudeId);
            float k         = Mathf.PI * 2f / Mathf.Max(material.GetFloat(WaveLengthId), 0.01f);
            float phase     = Time.timeSinceLevelLoad * material.GetFloat(WaveSpeedId) * Mathf.PI * 2f;
            float wave      = Mathf.Sin(x * k - phase) * 0.65f + Mathf.Sin(x * k * 2.3f + phase * 1.7f + 1.3f) * 0.35f;

            return SurfaceY - (wave * 0.5f + 0.5f) * amplitude / ppu;
        }

        private bool Overlaps(Bounds bounds)
        {
            Vector3Int min = tilemap.WorldToCell(bounds.min + new Vector3(contactInset, contactInset, 0f));
            Vector3Int max = tilemap.WorldToCell(bounds.max - new Vector3(contactInset, contactInset, 0f));

            for (int y = min.y; y <= max.y; y++)
            {
                for (int x = min.x; x <= max.x; x++)
                {
                    if (tilemap.HasTile(new Vector3Int(x, y, 0))) return true;
                }
            }

            return false;
        }

        private IEnumerator Capture()
        {
            IsCapturing = true;

            player.SetControlEnabled(false, true);
            player.Movement.Rigid2D.linearDamping = sinkDamping;

            float elapsed = 0f;

            while (elapsed < deathDelay)
            {
                if (player.CanControl) player.SetControlEnabled(false, true);

                elapsed += Time.deltaTime;
                SetAlpha(Mathf.Lerp(startAlpha, fadedAlpha, Easing.OutQuad(elapsed / fadeTime)));

                yield return null;
            }

            player.Die();
        }

        private void SetAlpha(float alpha)
        {
            Color color = tilemap.color;
            color.a       = alpha;
            tilemap.color = color;
        }
    }
}
