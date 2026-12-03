using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

[DisallowMultipleComponent]
public partial class BuildingConstruction : MonoBehaviour
{
    private static readonly int ProgressId     = Shader.PropertyToID("_Progress");
    private static readonly int ProgressRectId = Shader.PropertyToID("_ProgressRect");
    private static readonly int SegmentsId     = Shader.PropertyToID("_Segments");

    [Header("Material")]
    [SerializeField, FormerlySerializedAs("startMaterial")]
    private Material constructionMaterial;

    [Header("Effect")]
    [SerializeField] private GameObject frontEffectPrefab;
#if UNITY_EDITOR
    [SerializeField, HideInInspector] private bool frontEffectDefaultApplied;
#endif

    [Header("Timing")]
    [SerializeField] private float          buildDuration    = 2f;
    [SerializeField] private float          demolishDuration = 1f;
    [SerializeField] private AnimationCurve progressCurve    = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [SerializeField] private bool           useUnscaledTime;

    [Header("Behaviour")]
    [SerializeField] private bool skipFirstAnimation       = true;
    [SerializeField] private bool deactivateWhenDemolished = true;

    [Header("Preview")]
    [SerializeField] private float previewAlpha = 0.4f;

    [Header("Targets")]
    [SerializeField] private Renderer[]   targetRenderers;
    [SerializeField] private Collider2D[] targetColliders;
    [SerializeField] private LayerMask    colliderBlockers;
    [SerializeField] private bool         progressiveColliders   = true;
    [SerializeField] private float        colliderUpdateInterval = 0.15f;

    [Header("Events")]
    [SerializeField] private UnityEvent onBuildStarted    = new();
    [SerializeField] private UnityEvent onBuilt           = new();
    [SerializeField] private UnityEvent onDemolishStarted = new();
    [SerializeField] private UnityEvent onDemolished      = new();

    public event Action BuildStarted;
    public event Action DemolishStarted;
    public event Action Built;
    public event Action Demolished;

    public bool  IsBuilt     { get { EnsureInitialized(); return _targetBuilt; } }
    public bool  IsAnimating => _routine != null;
    public float Progress    => _progress;

    public bool  PreviewWhenDemolished { get; set; }

    private Material     _runtimeMaterial;
    private Material[][] _originalMaterials;
    private Coroutine    _routine;
    private float        _progress;
    private bool         _targetBuilt;
    private bool         _initialized;
    private bool         _hasReceivedState;

    private Rigidbody2D[] _bodies;
    private Vector3       _homePosition;
    private Quaternion    _homeRotation;

    private Color[] _previewColors;
    private bool    _previewShown;

    private GameObject               _frontEffect;
    private IConstructionFrontEffect _frontEffectHandler;
    private ParticleSystem           _frontParticle;
    private Bounds                   _effectBounds;
    private bool                     _effectPlaying;

    private void Awake()
    {
        EnsureInitialized();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (constructionMaterial == null)
        {
            var mat = FindAsset<Material>("ConstructMaterial", "Material");
            if (mat != null)
            {
                constructionMaterial = mat;
                UnityEditor.EditorUtility.SetDirty(this);
            }
        }

        if (!frontEffectDefaultApplied)
        {
            if (frontEffectPrefab == null)
            {
                frontEffectPrefab = FindAsset<GameObject>("BinaryBuildParticle", "Prefab");
            }

            if (frontEffectPrefab != null)
            {
                frontEffectDefaultApplied = true;
                UnityEditor.EditorUtility.SetDirty(this);
            }
        }
    }

    private static T FindAsset<T>(string assetName, string typeFilter) where T : UnityEngine.Object
    {
        foreach (var guid in UnityEditor.AssetDatabase.FindAssets($"{assetName} t:{typeFilter}"))
        {
            var path  = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null && asset.name == assetName) return asset;
        }
        return null;
    }
#endif

    private void OnDisable()
    {
        if (_routine == null) return;

        _routine  = null;
        _progress = _targetBuilt ? 1f : 0f;
        RestoreOriginalMaterials();
        EndProgressiveColliders();
        SetCollidersEnabled(_targetBuilt);
        EndFrontEffect();
    }

    private void OnDestroy()
    {
        if (_runtimeMaterial != null)
        {
            Destroy(_runtimeMaterial);
        }

        if (_frontEffect != null)
        {
            Destroy(_frontEffect);
        }
    }

    #region Public API
    public void SetBuilt(bool built)
    {
        EnsureInitialized();

        if (skipFirstAnimation && !_hasReceivedState)
        {
            SetBuiltImmediate(built);
            return;
        }

        if (built) Build();
        else       Demolish();
    }

    public void SetDemolished(bool demolished)
    {
        SetBuilt(!demolished);
    }

    [ContextMenu("Build")]
    public void Build()
    {
        EnsureInitialized();
        _hasReceivedState = true;

        if (_targetBuilt && gameObject.activeSelf) return; 

        _targetBuilt = true;
        gameObject.SetActive(true);
        HidePreview();

        if (!CanAnimate())
        {
            SetBuiltImmediate(true);
            return;
        }

        SetCollidersEnabled(false);
        SetRenderersEnabled(true);
        ApplyConstructionMaterial();

        onBuildStarted.Invoke();
        BuildStarted?.Invoke();
        StartProgress(1f, buildDuration);
    }

    [ContextMenu("Demolish")]
    public void Demolish()
    {
        EnsureInitialized();
        _hasReceivedState = true;

        if (!_targetBuilt) return;

        _targetBuilt = false;
        SetBodiesSimulated(false);

        if (!progressiveColliders) SetCollidersEnabled(false);

        if (!gameObject.activeInHierarchy || !CanAnimate())
        {
            SetBuiltImmediate(false);
            return;
        }

        ApplyConstructionMaterial();

        onDemolishStarted.Invoke();
        DemolishStarted?.Invoke();
        SoundManager.Play(SfxId.Demolish);
        StartProgress(0f, demolishDuration);
    }

    public void SetBuiltImmediate(bool built)
    {
        EnsureInitialized();
        _hasReceivedState = true;

        StopProgress();
        EndProgressiveColliders();
        EndFrontEffect();
        _targetBuilt = built;
        _progress    = built ? 1f : 0f;

        if (built)
        {
            gameObject.SetActive(true);
            FinishBuild();
        }
        else
        {
            SetCollidersEnabled(false);
            FinishDemolish();
        }
    }

    public bool TryGetBounds(out Bounds bounds)
    {
        EnsureInitialized();
        return TryGetWorldBounds(out bounds);
    }

    #endregion

    #region Internal

    private void EnsureInitialized()
    {
        if (_initialized) return;
        _initialized = true;

        if (targetRenderers == null || targetRenderers.Length == 0)
        {
            targetRenderers = CollectRenderers();
        }

        if (targetColliders == null || targetColliders.Length == 0)
        {
            targetColliders = GetComponentsInChildren<Collider2D>(true);
        }

        _bodies        = GetComponentsInChildren<Rigidbody2D>(true);
        _homePosition  = transform.localPosition;
        _homeRotation  = transform.localRotation;
        _previewColors = new Color[targetRenderers.Length];

        _originalMaterials = new Material[targetRenderers.Length][];
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            _originalMaterials[i] = targetRenderers[i] != null ? GetBuiltMaterials(targetRenderers[i]) : null;
        }

        if (constructionMaterial != null)
        {
            _runtimeMaterial = new Material(constructionMaterial) { name = $"{constructionMaterial.name} ({name})" };
        }
        else
        {
            Debug.LogWarning($"[BuildingConstruction] '{name}' 에 constructionMaterial 이 없어 건설 연출 없이 즉시 켜고 끕니다.", this);
        }

        _targetBuilt = gameObject.activeSelf;
        _progress    = _targetBuilt ? 1f : 0f;
    }

    private Material[] GetBuiltMaterials(Renderer r)
    {
        var materials = r.sharedMaterials;
        if (constructionMaterial == null) return materials;

        for (int m = 0; m < materials.Length; m++)
        {
            if (materials[m] == null || materials[m].shader != constructionMaterial.shader) continue;

            Debug.LogWarning($"[BuildingConstruction] '{r.name}' 의 머티리얼이 건설 셰이더({materials[m].name})로 되어 있어 " +
                             "완성 후에는 Sprite-Lit-Default 로 그립니다. 렌더러 머티리얼을 원래 스프라이트 머티리얼로 바꿔 주세요.", r);
            var fallback = GetDefaultSpriteMaterial();
            if (fallback != null) materials[m] = fallback;
        }
        return materials;
    }

    private static Material _defaultSpriteMaterial;

    private static Material GetDefaultSpriteMaterial()
    {
        if (_defaultSpriteMaterial == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
            if (shader != null)
            {
                _defaultSpriteMaterial = new Material(shader) { name = "Sprite-Lit-Default (Runtime)" };
            }
        }
        return _defaultSpriteMaterial;
    }

    private Renderer[] CollectRenderers()
    {
        var result = new List<Renderer>();
        foreach (var r in GetComponentsInChildren<Renderer>(true))
        {
            if (r is TilemapRenderer || r is SpriteRenderer)
            {
                result.Add(r);
            }
        }
        return result.ToArray();
    }

    private bool CanAnimate()
    {
        return _runtimeMaterial != null && gameObject.activeInHierarchy;
    }

    private void StartProgress(float target, float duration)
    {
        StopProgress();
        ApplyProgress();
        BeginFrontEffect();
        _routine = StartCoroutine(ProgressRoutine(target, duration));
        BeginProgressiveColliders();
    }

    private void StopProgress()
    {
        if (_routine == null) return;

        StopCoroutine(_routine);
        _routine = null;
    }

    private IEnumerator ProgressRoutine(float target, float duration)
    {
        while (_progress != target)
        {
            yield return null;

            float dt  = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            _progress = duration <= 0f ? target : Mathf.MoveTowards(_progress, target, dt / duration);
            ApplyProgress();
            UpdateFrontEffect();
        }

        _routine = null;
        EndFrontEffect();
        EndProgressiveColliders();

        if (target >= 1f)
        {
            FinishBuild();
        }
        else
        {
            SetCollidersEnabled(false);
            FinishDemolish();
        }
    }

    private void FinishBuild()
    {
        RestoreOriginalMaterials();
        HidePreview();
        SetRenderersEnabled(true);

        if (IsOccupiedByBlocker() && isActiveAndEnabled)
        {
            StartCoroutine(EnableCollidersWhenClear());
        }
        else
        {
            SetCollidersEnabled(true);
        }

        onBuilt.Invoke();
        Built?.Invoke();
    }

    private bool IsOccupiedByBlocker()
    {
        if (colliderBlockers.value == 0 || !TryGetWorldBounds(out var bounds)) return false;

        return sung_wook.BlockerQuery.AnyActorIn(bounds.center, bounds.size, colliderBlockers, transform);
    }

    private IEnumerator EnableCollidersWhenClear()
    {
        while (_targetBuilt && IsOccupiedByBlocker())
        {
            yield return new WaitForFixedUpdate();
        }

        if (_targetBuilt) SetCollidersEnabled(true);
    }

    private void FinishDemolish()
    {
        ReturnHome();

        if (PreviewWhenDemolished)
        {
            RestoreOriginalMaterials();
            ShowPreview();
        }
        else if (deactivateWhenDemolished)
        {
            RestoreOriginalMaterials();
            gameObject.SetActive(false);
        }
        else if (_runtimeMaterial != null)
        {
            ApplyConstructionMaterial();
        }
        else
        {
            SetRenderersEnabled(false);
        }

        onDemolished.Invoke();
        Demolished?.Invoke();
    }

    private void ApplyProgress()
    {
        if (_runtimeMaterial == null) return;

        _runtimeMaterial.SetFloat(ProgressId, progressCurve.Evaluate(_progress));
    }

    private void ApplyConstructionMaterial()
    {
        if (_runtimeMaterial == null) return;

        _runtimeMaterial.CopyPropertiesFromMaterial(constructionMaterial);

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            var r = targetRenderers[i];
            if (r == null) continue;

            int count     = Mathf.Max(1, _originalMaterials[i]?.Length ?? 1);
            var materials = new Material[count];
            for (int m = 0; m < count; m++)
            {
                materials[m] = _runtimeMaterial;
            }
            r.sharedMaterials = materials;
        }

        ApplyProgressRect();
        ApplyProgress();
    }

    private void ApplyProgressRect()
    {
        if (!TryGetWorldBounds(out var bounds)) return;

        _effectBounds = bounds;
        var size = bounds.size;
        _runtimeMaterial.SetVector(ProgressRectId, new Vector4(
            bounds.min.x,
            bounds.min.y,
            size.x > 0f ? 1f / size.x : 0f,
            size.y > 0f ? 1f / size.y : 0f));
    }

    private bool TryGetWorldBounds(out Bounds bounds)
    {
        bounds = default;
        bool hasBounds = false;

        foreach (var r in targetRenderers)
        {
            if (r == null) continue;

            Bounds b;
            if (r is TilemapRenderer && r.TryGetComponent(out Tilemap tilemap))
            {
                tilemap.CompressBounds();
                var cells = tilemap.cellBounds;
                if (cells.size.x <= 0 || cells.size.y <= 0) continue;

                b = new Bounds(tilemap.CellToWorld(cells.min), Vector3.zero);
                b.Encapsulate(tilemap.CellToWorld(cells.max));
            }
            else if (r is SpriteRenderer sr && sr.sprite != null)
            {
                var local = sr.sprite.bounds;
                b = new Bounds(sr.transform.TransformPoint(local.min), Vector3.zero);
                b.Encapsulate(sr.transform.TransformPoint(local.max));
            }
            else
            {
                b = r.bounds;
            }

            if (hasBounds) bounds.Encapsulate(b);
            else           bounds = b;
            hasBounds = true;
        }

        return hasBounds;
    }

    private void RestoreOriginalMaterials()
    {
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            if (targetRenderers[i] != null && _originalMaterials[i] != null)
            {
                targetRenderers[i].sharedMaterials = _originalMaterials[i];
            }
        }
    }

    private void SetCollidersEnabled(bool isEnabled)
    {
        foreach (var c in targetColliders)
        {
            if (c != null) c.enabled = isEnabled;
        }

        SetBodiesSimulated(isEnabled);
    }

    private void SetBodiesSimulated(bool simulated)
    {
        foreach (var body in _bodies)
        {
            if (body != null && body.bodyType == RigidbodyType2D.Dynamic) body.simulated = simulated;
        }
    }

    private void ReturnHome()
    {
        bool hasDynamicBody = false;

        foreach (var body in _bodies)
        {
            if (body == null || body.bodyType != RigidbodyType2D.Dynamic) continue;

            body.linearVelocity  = Vector2.zero;
            body.angularVelocity = 0f;
            hasDynamicBody       = true;
        }

        if (hasDynamicBody) transform.SetLocalPositionAndRotation(_homePosition, _homeRotation);
    }

    private void ShowPreview()
    {
        gameObject.SetActive(true);
        SetRenderersEnabled(true);

        if (_previewShown) return;
        _previewShown = true;

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            if (targetRenderers[i] == null) continue;

            _previewColors[i] = GetColor(targetRenderers[i]);

            var faded = _previewColors[i];
            faded.a *= Mathf.Clamp01(previewAlpha);
            SetColor(targetRenderers[i], faded);
        }
    }

    private void HidePreview()
    {
        if (!_previewShown) return;
        _previewShown = false;

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            if (targetRenderers[i] != null) SetColor(targetRenderers[i], _previewColors[i]);
        }
    }

    private static Color GetColor(Renderer r)
    {
        if (r is SpriteRenderer sr) return sr.color;
        if (r is TilemapRenderer && r.TryGetComponent(out Tilemap tilemap)) return tilemap.color;

        return Color.white;
    }

    private static void SetColor(Renderer r, Color color)
    {
        if (r is SpriteRenderer sr) sr.color = color;
        else if (r is TilemapRenderer && r.TryGetComponent(out Tilemap tilemap)) tilemap.color = color;
    }

    private void SetRenderersEnabled(bool isEnabled)
    {
        foreach (var r in targetRenderers)
        {
            if (r != null) r.enabled = isEnabled;
        }
    }

    #endregion

}
