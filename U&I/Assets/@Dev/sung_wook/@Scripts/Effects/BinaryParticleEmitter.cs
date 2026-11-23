using System.Collections.Generic;
using UnityEngine;

public class BinaryParticleEmitter : MonoBehaviour, IConstructionFrontEffect
{
    [Header("Digits")]
    [SerializeField] private Sprite[] digitSprites;
    [SerializeField] private Material material;
    [SerializeField] private float    flickerInterval = 0.04f;
    [SerializeField] private float    flickerChance   = 0.45f;

    [Header("Dot Sparks")]
    [SerializeField] private Sprite dotSprite;
    [SerializeField] private float  dotChance = 0.45f;

    [Header("Emission")]
    [SerializeField] private float      emitRate         = 30f;
    [SerializeField] private float      crackleRate      = 7f;
    [SerializeField] private Vector2Int crackleCount     = new(3, 7);
    [SerializeField] private Vector2    spawnAreaSize    = new(0.1f, 0.1f);
    [SerializeField] private int        finishBurstCount = 18;
    [SerializeField] private bool       burstAcrossArea;
    [SerializeField] private int        maxParticles     = 220;

    [Header("Spark Motion")]
    [SerializeField] private Vector2 lifetimeRange = new(0.3f, 0.6f);
    [SerializeField] private Vector2 speedRange    = new(2.5f, 6f);
    [SerializeField] private float   spreadAngle   = 160f;
    [SerializeField] private float   gravity       = -14f;
    [SerializeField] private float   drag          = 2.5f;
    [SerializeField] private float   pixelsPerUnit = 16f;

    [Header("Size")]
    [SerializeField] private Vector2 sizeRange         = new(1f, 1f);
    [SerializeField] private float   endSizeMultiplier = 1f;

    [Header("Color")]
    [SerializeField] private Color spawnColor = new(1.00f, 1.00f, 1.00f, 1f);
    [SerializeField] private Color mainColor  = new(0.22f, 1.00f, 0.00f, 1f); 
    [SerializeField] private Color fadeColor  = new(0.04f, 0.36f, 0.00f, 0f); 

    [Header("Sorting")]
    [SerializeField] private int sortingOffset = 1;

    private struct Particle
    {
        public SpriteRenderer Renderer;
        public Vector2        Position;
        public Vector2        Velocity;
        public float          Age;
        public float          Lifetime;
        public float          Size;
        public float          NextFlicker;
        public int            Digit;
        public bool           IsDot;
    }

    private readonly List<Particle>        _particles = new();
    private readonly Stack<SpriteRenderer> _pool      = new();

    private Vector3 _front;
    private bool    _emitting;
    private float   _emitAccumulator;
    private int     _sortingLayerId;
    private int     _sortingOrder;

    #region IConstructionFrontEffect

    public void Begin(Renderer reference)
    {
        if (reference != null)
        {
            _sortingLayerId = reference.sortingLayerID;
            _sortingOrder   = reference.sortingOrder + sortingOffset;
        }

        _emitting        = true;
        _emitAccumulator = 0f;
    }

    public void SetFront(Vector3 worldPosition)
    {
        _front = worldPosition;
    }

    public void End(Bounds area)
    {
        _emitting = false;

        for (int i = 0; i < finishBurstCount; i++)
        {
            Vector2 point = burstAcrossArea ? new Vector2(Random.Range(area.min.x, area.max.x), Random.Range(area.min.y, area.max.y)) : RandomPointAroundFront();
            Spawn(point);
        }
    }

    #endregion

    private void Update()
    {
        float dt = Time.deltaTime;

        if (_emitting)
        {
            _emitAccumulator += emitRate * dt;
            while (_emitAccumulator >= 1f)
            {
                _emitAccumulator -= 1f;
                Spawn(RandomPointAroundFront());
            }

            if (Random.value < crackleRate * dt)
            {
                int count = Random.Range(crackleCount.x, crackleCount.y + 1);
                var point = RandomPointAroundFront();
                for (int i = 0; i < count; i++)
                {
                    Spawn(point);
                }
            }
        }

        float dragFactor = 1f / (1f + drag * dt);

        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            var p = _particles[i];
            p.Age += dt;

            if (p.Age >= p.Lifetime)
            {
                Release(p.Renderer);
                _particles.RemoveAt(i);
                continue;
            }

            p.Velocity.y += gravity * dt;
            p.Velocity   *= dragFactor;
            p.Position   += p.Velocity * dt;

            if (!p.IsDot && p.Age >= p.NextFlicker)
            {
                p.NextFlicker += flickerInterval;
                if (Random.value < flickerChance)
                {
                    p.Digit           = 1 - p.Digit;
                    p.Renderer.sprite = GetSprite(p.Digit);
                }
            }

            float t = p.Age / p.Lifetime;
            p.Renderer.color = t < 0.15f
                ? Color.Lerp(spawnColor, mainColor, t / 0.15f)
                : Color.Lerp(mainColor, fadeColor, (t - 0.15f) / 0.85f);

            float scale = p.IsDot ? 1f : p.Size * Mathf.Lerp(1f, endSizeMultiplier, t);
            p.Renderer.transform.localScale = new Vector3(scale, scale, 1f);
            p.Renderer.transform.position   = Snap(p.Position);

            _particles[i] = p;
        }
    }

    private Vector2 RandomPointAroundFront()
    {
        return (Vector2)_front + new Vector2(
            Random.Range(-0.5f, 0.5f) * spawnAreaSize.x,
            Random.Range(-0.5f, 0.5f) * spawnAreaSize.y);
    }

    private void Spawn(Vector2 position)
    {
        if (digitSprites == null || digitSprites.Length == 0) return;
        if (_particles.Count >= maxParticles) return;

        float angle = (90f + Random.Range(-0.5f, 0.5f) * spreadAngle) * Mathf.Deg2Rad;
        float speed = Random.Range(speedRange.x, speedRange.y);
        float size  = Random.Range(sizeRange.x, sizeRange.y);
        int   digit = Random.Range(0, 2);
        bool  isDot = dotSprite != null && Random.value < dotChance;

        if (isDot)
        {
            speed *= 1.3f;
            size   = 1f;
        }

        var sr = Acquire();
        sr.sprite                     = isDot ? dotSprite : GetSprite(digit);
        sr.color                      = spawnColor;
        sr.sortingLayerID             = _sortingLayerId;
        sr.sortingOrder               = _sortingOrder;
        sr.transform.localScale       = new Vector3(size, size, 1f);
        sr.transform.position         = Snap(position);

        _particles.Add(new Particle
        {
            Renderer    = sr,
            Position    = position,
            Velocity    = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed,
            Age         = 0f,
            Lifetime    = Random.Range(lifetimeRange.x, lifetimeRange.y) * (isDot ? 0.8f : 1f),
            Size        = size,
            NextFlicker = flickerInterval,
            Digit       = digit,
            IsDot       = isDot,
        });
    }

    private Sprite GetSprite(int digit)
    {
        return digitSprites[Mathf.Min(digit, digitSprites.Length - 1)];
    }

    private Vector3 Snap(Vector2 position)
    {
        if (pixelsPerUnit <= 0f) return position;

        return new Vector3(
            Mathf.Round(position.x * pixelsPerUnit) / pixelsPerUnit,
            Mathf.Round(position.y * pixelsPerUnit) / pixelsPerUnit,
            0f);
    }

    private SpriteRenderer Acquire()
    {
        if (_pool.Count > 0)
        {
            var pooled = _pool.Pop();
            pooled.gameObject.SetActive(true);
            return pooled;
        }

        var go = new GameObject("Digit");
        go.transform.SetParent(transform, false);

        var sr = go.AddComponent<SpriteRenderer>();
        if (material != null)
        {
            sr.sharedMaterial = material;
        }
        return sr;
    }

    private void Release(SpriteRenderer sr)
    {
        sr.gameObject.SetActive(false);
        _pool.Push(sr);
    }
}
