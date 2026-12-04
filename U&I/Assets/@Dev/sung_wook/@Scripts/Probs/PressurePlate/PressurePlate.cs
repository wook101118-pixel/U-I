using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace sung_wook
{
    public class PressurePlate : MonoBehaviour
    {
        [Header("Detect")]
        [SerializeField] private BoxCollider2D detectArea;
        [SerializeField] private int           requiredWeight = 1;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer plateRenderer;
        [SerializeField] private Sprite[]       pressFrames;
        [SerializeField] private float          frameTime = 0.05f;

        [Header("Events")]
        [SerializeField] private UnityEvent<bool> onStateChanged = new();
        [SerializeField] private UnityEvent<bool>       onPressed      = new();
        [SerializeField] private UnityEvent<bool>       onReleased     = new();

        public bool IsPressed     { get; private set; }
        public int  CurrentWeight { get; private set; }

        private bool                           _initialized;
        private int                            _frame;
        private float                          _frameTimer;

        private static readonly List<PressurePlate> Plates = new();

        public static IReadOnlyList<PressurePlate> All => Plates;

        private void OnEnable()
        {
            Plates.Add(this);
        }

        private void OnDisable()
        {
            Plates.Remove(this);
        }

        private void Awake()
        {
            if (detectArea == null) detectArea = GetComponent<BoxCollider2D>();
        }

        private void Start()
        {
            Evaluate(force: true);
        }

        private void FixedUpdate()
        {
            Evaluate(force: false);
        }

        private void Update()
        {
            StepAnimation();
        }

        private void Evaluate(bool force)
        {
            CurrentWeight = WeightProviders.GetWeightIn(detectArea.bounds);
            bool pressed  = CurrentWeight >= requiredWeight;

            if (!force && _initialized && pressed == IsPressed) return;

            if (!_initialized)
            {
                _frame = pressed && pressFrames != null ? Mathf.Max(0, pressFrames.Length - 1) : 0;
                ApplyFrame();
            }
            else if (pressed && !IsPressed)
            {
                SoundManager.Instance.PlaySFX((int)SfxId.PlatePress);
            }

            _initialized = true;
            IsPressed    = pressed;

            onStateChanged.Invoke(pressed);
            if (pressed)
            {
                onPressed.Invoke(true);
            }
            
            else         onReleased.Invoke(false);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            
        }

        private void StepAnimation()
        {
            if (plateRenderer == null || pressFrames == null || pressFrames.Length == 0) return;

            int target = IsPressed ? pressFrames.Length - 1 : 0;
            if (_frame == target)
            {
                _frameTimer = 0f;
                return;
            }

            _frameTimer += Time.deltaTime;
            float step = Mathf.Max(0.0001f, frameTime);

            while (_frameTimer >= step && _frame != target)
            {
                _frameTimer -= step;
                _frame      += _frame < target ? 1 : -1;
            }

            ApplyFrame();
        }

        private void ApplyFrame()
        {
            if (plateRenderer == null || pressFrames == null || pressFrames.Length == 0) return;

            _frame = Mathf.Clamp(_frame, 0, pressFrames.Length - 1);
            if (pressFrames[_frame] != null) plateRenderer.sprite = pressFrames[_frame];
        }
 
        #if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            var area = detectArea != null ? detectArea : GetComponent<BoxCollider2D>();
            if (area == null) return;

            Gizmos.color = IsPressed ? Color.green : Color.yellow;
            Gizmos.DrawWireCube(area.bounds.center, area.bounds.size);
        }
        #endif
    }
}
