using UnityEngine;

namespace sung_wook.Utils
{
    public class SpriteCollider : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer spriteRenderer;
        [SerializeField]
        private Collider2D collider2D;

        // private void Awake()
        // {
        //     spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        //     collider2D = GetComponent<Collider2D>();
        // }

        private void Update()
        {
            SetupCollider2D();
        }

        private void SetupCollider2D()
        {
            if (spriteRenderer == null ||
                spriteRenderer.sprite == null ||
                collider2D == null)
            {
                return;
            }

            Bounds bounds = spriteRenderer.sprite.bounds;
            Vector2 size = bounds.size;

            collider2D.offset = bounds.center;

            if (collider2D is BoxCollider2D box)
            {
                box.size = size;
            }
            else if (collider2D is CircleCollider2D circle)
            {
                circle.radius = size.magnitude * 0.5f;
            }
            else if (collider2D is CapsuleCollider2D capsule)
            {
                capsule.size = size;
            }
        }
    }
}