using UnityEngine;

namespace sung_wook
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class BoxDropSound : MonoBehaviour
    {
        [SerializeField] private float minFallSpeed = 2.5f;

        private Rigidbody2D body;
        private float       fallSpeed;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            fallSpeed = Vector2.Dot(body.linearVelocity, Physics2D.gravity.normalized);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (fallSpeed >= minFallSpeed) SoundManager.Instance.PlaySFX((int)SfxId.BoxDrop);
        }
    }
}
