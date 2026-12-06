using System.Collections;
using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class FloatingFile : MonoBehaviour
    {
        [SerializeField]
        private ToxicLake               lake;
        [SerializeField]
        private float                   floatDepth = 0.4f;
        [SerializeField]
        private float                   waterDamping = 3.5f;
        [SerializeField]
        private float                   waterDrag = 2f;
        [SerializeField]
        private float                   entryDip = 0.5f;
        [SerializeField]
        private float                   riseTime = 0.8f;

        private Rigidbody2D             body;
        private Collider2D              box;

        public bool                     HasLanded  { get; private set; }
        public bool                     IsEntering { get; private set; }
        public float                    Submerged  { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            box  = TryGetComponent(out CompositeCollider2D composite) ? composite : GetComponent<Collider2D>();
        }

        private void OnDisable()
        {
            ResetState();
        }

        private void ResetState()
        {
            StopAllCoroutines();
            HasLanded  = false;
            IsEntering = false;
            Submerged  = 0f;
        }

        private void FixedUpdate()
        {
            if (lake == null) return;

            if (!body.simulated)
            {
                if (HasLanded) ResetState();
                return;
            }

            Bounds bounds = box.bounds;
            Submerged = lake.Covers(bounds.center.x) ? Mathf.Clamp01((lake.SurfaceAt(bounds.center.x) - bounds.min.y) / bounds.size.y) : 0f;

            if (IsEntering || Submerged <= 0f) return;

            if (!HasLanded)
            {
                StartCoroutine(Enter());
                return;
            }

            Vector2 gravity = Physics2D.gravity * body.gravityScale;
            Vector2 drag    = new Vector2(-body.linearVelocity.x * waterDrag, -body.linearVelocity.y * waterDamping);
            float   contact = Mathf.Min(1f, Submerged / floatDepth);

            if (gravity.y < 0f)
            {
                body.AddForce(-gravity * body.mass * (Submerged / floatDepth));
            }

            body.AddForce(drag * body.mass * contact);
        }

        private float RestY(float bottomOffset)
        {
            float x = body.position.x;
            return lake.SurfaceAt(x) - floatDepth * box.bounds.size.y + bottomOffset;
        }

        private IEnumerator Enter()
        {
            HasLanded  = true;
            IsEntering = true;

            float speed        = Mathf.Max(-body.linearVelocity.y, 1f);
            float bottomOffset = body.position.y - box.bounds.min.y;
            Vector2 start      = body.position;

            float low     = RestY(bottomOffset) - entryDip;
            float plunge  = Mathf.Clamp(2f * (start.y - low) / speed, 0.2f, 0.9f);
            float elapsed = 0f;

            while (elapsed < plunge)
            {
                elapsed += Time.fixedDeltaTime;
                Steer(start.x, Mathf.LerpUnclamped(start.y, low, Easing.OutQuad(elapsed / plunge)));
                yield return new WaitForFixedUpdate();
            }

            elapsed = 0f;

            while (elapsed < riseTime)
            {
                elapsed += Time.fixedDeltaTime;
                Steer(start.x, Mathf.LerpUnclamped(low, RestY(bottomOffset), Easing.InOutSine(elapsed / riseTime)));
                yield return new WaitForFixedUpdate();
            }

            body.linearVelocity = Vector2.zero;
            IsEntering          = false;
        }

        private void Steer(float x, float y)
        {
            float   dt      = Time.fixedDeltaTime;
            Vector2 gravity = Physics2D.gravity * body.gravityScale;
            body.linearVelocity = (new Vector2(x, y) - body.position) / dt - gravity * dt;
        }
    }
}
