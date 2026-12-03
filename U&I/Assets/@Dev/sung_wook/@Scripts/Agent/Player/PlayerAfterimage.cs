using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlayerAfterimage : MonoBehaviour, IPoolable
    {
        public const string     PoolKey = "PlayerAfterimage";
        public string           ItemName => PoolKey;

        private SpriteRenderer  spriteRenderer;
        private Transform       poolParent;
        private PoolManager     ownerPool;
        private Color           startColor;
        private float           lifeTime;
        private float           elapsed;
        private bool            playing;
        private bool            initialized;

        private void Awake()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (initialized) return;

            spriteRenderer = GetComponent<SpriteRenderer>();
            poolParent     = transform.parent;
            initialized    = true;
        }

        public void ResetItem()
        {
            Initialize();
            playing = false;
            spriteRenderer.enabled = false;
        }

        public GameObject GetGameObject() => gameObject;

        public void Show(Sprite sprite, Transform sourceTransform, Color color, float duration, PoolManager pool, string sortingLayer, int sortingOrder)
        {
            Initialize();

            ownerPool = pool;
            startColor = color;
            lifeTime = Mathf.Max(0.01f, duration);
            elapsed = 0f;

            transform.SetParent(null, false);
            transform.SetPositionAndRotation(sourceTransform.position, sourceTransform.rotation);
            transform.localScale = sourceTransform.lossyScale;

            spriteRenderer.sprite = sprite;
            spriteRenderer.flipX = false;
            spriteRenderer.flipY = false;
            spriteRenderer.sortingLayerName = sortingLayer;
            spriteRenderer.sortingOrder = sortingOrder;
            spriteRenderer.color = startColor;

            gameObject.SetActive(true);
            spriteRenderer.enabled = true;
            playing = true;
        }

        private void Update()
        {
            if (!playing) return;

            elapsed += Time.deltaTime;

            Color color = startColor;
            color.a *= 1f - Mathf.Clamp01(elapsed / lifeTime);
            spriteRenderer.color = color;

            if (elapsed < lifeTime) return;

            playing = false;
            spriteRenderer.enabled = false;
            transform.SetParent(poolParent, false);

            if (ownerPool != null)
                ownerPool.Push(this);
            else
                Destroy(gameObject);
        }

        private void OnDisable()
        {
            playing = false;
        }
    }
}