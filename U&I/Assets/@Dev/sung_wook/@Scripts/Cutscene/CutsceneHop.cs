using System.Collections;
using UnityEngine;

namespace sung_wook
{
    public class CutsceneHop : MonoBehaviour
    {
        [SerializeField] private float height   = 0.6f;
        [SerializeField] private float riseTime = 0.22f;
        [SerializeField] private float fallTime = 0.2f;

        private Rigidbody2D body;
        private Coroutine   hop;

        private void Awake()
        {
            body = GetComponentInParent<Rigidbody2D>();
        }

        private void OnDisable()
        {
            if (hop == null) return;

            StopCoroutine(hop);
            hop = null;
            if (body != null) body.simulated = true;
        }

        public void Hop()
        {
            if (body == null) return;
            if (hop != null) StopCoroutine(hop);
            hop = StartCoroutine(HopRoutine());
        }

        private IEnumerator HopRoutine()
        {
            Transform target = body.transform;
            Vector3   ground = target.position;
            Vector3   top    = ground + Vector3.up * height;

            body.simulated      = false;
            body.linearVelocity = Vector2.zero;

            for (float t = 0f; t < riseTime; t += Time.deltaTime)
            {
                target.position = Vector3.LerpUnclamped(ground, top, Easing.OutQuad(t / riseTime));
                yield return null;
            }

            for (float t = 0f; t < fallTime; t += Time.deltaTime)
            {
                target.position = Vector3.LerpUnclamped(top, ground, 1f - Easing.OutQuad(1f - t / fallTime));
                yield return null;
            }

            target.position = ground;
            body.simulated  = true;
            hop             = null;
        }
    }
}
