using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace sung_wook
{
    [RequireComponent(typeof(Collider2D))]
    public class WorldFilePickup : MonoBehaviour, IInteractableHold, IInteractableCharge, IWeightProvider
    {
        [Header("File")]
        [SerializeField] private FileDefineSO   file;
        [SerializeField] private string         instanceId;
        [SerializeField] private string         targetFolderId = FileSystemState.DefaultPickupFolderId;
        [SerializeField] private bool           corrupted;
        [SerializeField] private FileDefineSO   lockKey;
        [SerializeField] private FileSystemState state;
        [SerializeField] private ZipContent[]   zipContents = Array.Empty<ZipContent>();

        [Serializable]
        private struct ZipContent
        {
            public string       instanceId;
            public FileDefineSO file;
        }

        [Header("Charge")]
        [SerializeField] private float          holdDuration  = 1f;
        [SerializeField] private float          decayDelay    = 0.4f;
        [SerializeField] private float          decayDuration = 0.8f;

        [Header("World UI")]
        [SerializeField] private CanvasGroup    promptGroup;
        [SerializeField] private Image          keycap;
        [SerializeField] private Sprite         keycapUp;
        [SerializeField] private Sprite         keycapDown;
        [SerializeField] private TMP_Text       keyLabel;
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private CanvasGroup    chargeGroup;
        [SerializeField] private Image          chargeFill;
        [SerializeField] private float          fadeTime = 0.2f;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer fileRenderer;
        [SerializeField] private FileObjectController fileObject;

        [Header("Toss")]
        [SerializeField] private Vector2        tossDistance = new(1.5f, 3f);
        [SerializeField] private float          tossHeight   = 1.5f;
        [SerializeField] private float          tossDuration = 0.8f;
        [SerializeField] private float          riseRatio    = 0.3f;
        [SerializeField] private LayerMask      groundLayers = GameLayers.GroundMask;
        [SerializeField] private bool           snapToPlates = true;


        private FileSystemState _state;
        private Collider2D      _collider;
        private float           _progress;
        private float           _idleTime;
        private int             _heldFrame = -10;
        private bool            _inRange;
        private bool            _picked;
        private bool            _tossing;
        private bool            _statusApplied;

        public FileDefineSO File       => file;
        public string       InstanceId => instanceId;

        public bool  CanInteract  => !_picked && !_tossing && file != null && State != null;

        public int Weight =>
            !_picked && file != null && file.isZip && State != null ? State.GetZipContents(instanceId).Count : 0;

        public int GetWeightIn(Bounds area)
        {
            if (_tossing || fileRenderer == null) return 0;

            int weight = Weight;
            return weight > 0 && fileRenderer.bounds.Intersects(area) ? weight : 0;
        }

        private void OnEnable()
        {
            WeightProviders.Register(this);
        }

        private void OnDisable()
        {
            WeightProviders.Unregister(this);
        }
        public float HoldDuration => holdDuration;

        private FileSystemState State
        {
            get
            {
                if (_state == null) _state = state != null ? state : FindFirstObjectByType<FileSystemState>();
                return _state != null && _state.IsInitialized ? _state : null;
            }
        }

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            if (fileObject == null) fileObject = GetComponent<FileObjectController>();
            if (fileRenderer == null) fileRenderer = GetComponentInChildren<SpriteRenderer>();

            if (promptGroup != null) promptGroup.alpha = 0f;
            if (chargeGroup != null) chargeGroup.alpha = 0f;
            if (chargeFill != null)  chargeFill.fillAmount = 0f;
        }

        private void Start()
        {
            if (fileObject != null && file != null && file.worldObjectData != null)
            {
                fileObject.SetFileObjectData(file.worldObjectData);
            }

            ApplyInitialStatus();
            UpdateKeyLabel();
        }

        public void Setup(FileDefineSO define, string id, string returnFolderId, FileSystemState owner = null)
        {
            if (owner != null) state = owner;

            file            = define;
            instanceId      = id;
            targetFolderId  = returnFolderId;
            _statusApplied  = true;

            if (fileObject != null && define != null && define.worldObjectData != null)
            {
                fileObject.SetFileObjectData(define.worldObjectData);
            }
        }

        private void ApplyInitialStatus()
        {
            if (_statusApplied || State == null || string.IsNullOrEmpty(instanceId)) return;

            _statusApplied = true;
            State.SetStatus(instanceId, corrupted, lockKey);

            if (file != null && file.isZip && zipContents != null)
            {
                foreach (var content in zipContents)
                {
                    State.RegisterZipContent(instanceId, content.instanceId, content.file);
                }
            }
        }

        private void UpdateKeyLabel()
        {
            if (keyLabel == null) return;

            var action = interactAction != null ? interactAction.action : null;
            string text = action != null ? action.GetBindingDisplayString() : string.Empty;
            keyLabel.text = string.IsNullOrEmpty(text) ? "E" : text;
        }

        #region Charge

        public void SetCharging(bool held)
        {
            if (held) _heldFrame = Time.frameCount;
        }

        public void Interact()
        {
            TryPickup();
        }

        private void Update()
        {
            if (_picked) return;

            bool held = CanInteract && _inRange && Time.frameCount - _heldFrame <= 1;

            if (held)
            {
                _idleTime = 0f;
                _progress = Mathf.MoveTowards(_progress, 1f, Time.deltaTime / Mathf.Max(0.01f, holdDuration));
            }
            else
            {
                _idleTime += Time.deltaTime;
                if (_idleTime >= decayDelay)
                {
                    _progress = Mathf.MoveTowards(_progress, 0f, Time.deltaTime / Mathf.Max(0.01f, decayDuration));
                }
            }

            if (chargeFill != null) chargeFill.fillAmount = _progress;
            if (keycap != null && keycapUp != null) keycap.sprite = held && keycapDown != null ? keycapDown : keycapUp;

            FadeTo(chargeGroup, _progress > 0f ? 1f : 0f);
            FadeTo(promptGroup, _inRange && CanInteract ? 1f : 0f);

            if (_progress >= 1f) TryPickup();
        }

        private void FadeTo(CanvasGroup group, float target)
        {
            if (group == null) return;

            float step = fadeTime > 0f ? Time.deltaTime / fadeTime : 1f;
            group.alpha = Mathf.MoveTowards(group.alpha, target, step);
        }

        private void TryPickup()
        {
            if (_picked || !CanInteract) return;

            if (!State.RegisterFile(instanceId, file, targetFolderId))
            {
                _progress = 0f;
                _idleTime = decayDelay;
                StartCoroutine(FlashRefused());
                return;
            }

            _picked = true;
            if (_collider != null) _collider.enabled = false;
            StartCoroutine(FadeOutAndDestroy());
        }

        private IEnumerator FadeOutAndDestroy()
        {
            if (chargeFill != null) chargeFill.fillAmount = 1f;

            float duration = Mathf.Max(0.01f, fadeTime * 1.5f);
            float promptStart = promptGroup != null ? promptGroup.alpha : 0f;
            float chargeStart = chargeGroup != null ? chargeGroup.alpha : 0f;
            Color color       = fileRenderer != null ? fileRenderer.color : Color.white;
            Vector3 start     = transform.position;

            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                if (promptGroup != null) promptGroup.alpha = Mathf.Lerp(promptStart, 0f, k);
                if (chargeGroup != null) chargeGroup.alpha = Mathf.Lerp(chargeStart, 0f, k);
                if (fileRenderer != null) fileRenderer.color = new Color(color.r, color.g, color.b, color.a * (1f - k));
                transform.position = start + Vector3.up * (0.25f * k);
                yield return null;
            }

            Destroy(gameObject);
        }

        private IEnumerator FlashRefused()
        {
            if (fileRenderer == null) yield break;

            Color original = fileRenderer.color;
            for (int i = 0; i < 2; i++)
            {
                fileRenderer.color = new Color(1f, 0.35f, 0.35f, original.a);
                yield return new WaitForSeconds(0.08f);
                fileRenderer.color = original;
                yield return new WaitForSeconds(0.08f);
            }
        }

        #endregion

        #region Range

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<Player>() != null) _inRange = true;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponentInParent<Player>() != null) _inRange = false;
        }

        #endregion

        #region Toss

        public void Toss(Vector3 origin)
        {
            StartCoroutine(TossRoutine(origin));
        }

        private IEnumerator TossRoutine(Vector3 origin)
        {
            _tossing = true;
            transform.position = origin;

            float direction = UnityEngine.Random.value < 0.5f ? -1f : 1f;
            float distance  = UnityEngine.Random.Range(Mathf.Min(tossDistance.x, tossDistance.y), Mathf.Max(tossDistance.x, tossDistance.y));

            if (snapToPlates && Weight > 0 && TryFindPlate(origin, out float plateX))
            {
                direction = plateX >= origin.x ? 1f : -1f;
                distance  = Mathf.Abs(plateX - origin.x);
            }

            var wall = Physics2D.Raycast(origin, Vector2.right * direction, distance, groundLayers);
            if (wall.collider != null) distance = Mathf.Max(0f, wall.distance - 0.5f);

            float targetX = origin.x + direction * distance;
            float landY   = FindLandingY(targetX, origin.y);
            float apexY   = Mathf.Max(origin.y, landY) + tossHeight;
            float rise    = Mathf.Clamp(riseRatio, 0.05f, 0.95f);
            float duration = Mathf.Max(0.05f, tossDuration);

            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                float x = Mathf.Lerp(origin.x, targetX, Easing.OutQuad(k));
                float y = k < rise
                    ? Mathf.Lerp(origin.y, apexY, Easing.OutQuad(k / rise))
                    : Mathf.LerpUnclamped(apexY, landY, Easing.OutBounce((k - rise) / (1f - rise)));

                transform.position = new Vector3(x, y, origin.z);
                yield return null;
            }

            transform.position = new Vector3(targetX, landY, origin.z);
            _tossing = false;
        }

        private bool TryFindPlate(Vector3 origin, out float plateX)
        {
            plateX = 0f;
            float best = float.MaxValue;
            float reach = Mathf.Max(tossDistance.x, tossDistance.y);

            foreach (var plate in PressurePlate.All)
            {
                Vector3 p = plate.transform.position;
                float dx = Mathf.Abs(p.x - origin.x);
                if (dx > reach || Mathf.Abs(p.y - origin.y) > 2f || dx >= best) continue;

                var wall = Physics2D.Raycast(origin, Vector2.right * Mathf.Sign(p.x - origin.x), dx, groundLayers);
                if (wall.collider != null) continue;

                best   = dx;
                plateX = p.x;
            }
            return best < float.MaxValue;
        }

        private float FindLandingY(float targetX, float originY)
        {
            var hit = Physics2D.Raycast(new Vector2(targetX, originY + 0.5f), Vector2.down, 30f, groundLayers);
            if (hit.collider == null) return originY;

            float bottomOffset = fileRenderer != null ? transform.position.y - fileRenderer.bounds.min.y : 0f;
            return hit.point.y + bottomOffset;
        }

        #endregion
    }
}
