using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace sung_wook
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class PortalSuction : MonoBehaviour
    {
        [SerializeField]
        private Transform    center;
        [SerializeField]  
        private float        pullDuration = 0.6f;
        [SerializeField]
        private float        turns = 1.5f;
        [SerializeField]
        private Ease         pullEase = Ease.Linear;
        [SerializeField]
        private Ease         spinEase = Ease.InQuad;
        [SerializeField]
        private Ease         scaleEase = Ease.InQuad;
        [SerializeField]
        private float        rotations = 2f;
        [SerializeField]
        private Ease         rotationEase = Ease.InQuad;
        [SerializeField]
        private AnimationClip absorbClip;
        [SerializeField]
        private UnityEvent   onAbsorbed = new();
  
        public UnityEvent    OnAbsorbed => onAbsorbed;
  
        private Player       target;
        private Transform    visual;
        private Animator     animator;
        private Vector3      startPosition;
        private Vector3      startScale;
        private Quaternion   startRotation;
        private Vector3      startLocalPosition;
        private bool         wasSimulated;
        private bool         wasMovementEnabled;
        private bool         wasAnimatorEnabled;

        private void OnTriggerEnter2D(Collider2D other)
        {
            Player player = other.GetComponentInParent<Player>();
            
            if (player == null || !player.CanControl)
            {
                return;
            }

            StartCoroutine(Absorb(player));
        }

        private IEnumerator Absorb(Player player)
        {
            SoundManager.Instance.PlaySFX((int)SfxId.PortalEnter);

            target   = player;
            visual   = player.Renderer.transform;
            animator = player.GetComponentInChildren<Animator>();

            Rigidbody2D rigid = player.Movement.Rigid2D;
            
            startPosition = player.transform.position;
            startScale = visual.localScale;
            startRotation = visual.localRotation;
            startLocalPosition = visual.localPosition;
            wasSimulated = rigid.simulated;
            wasMovementEnabled = player.Movement.enabled;
            wasAnimatorEnabled = animator.enabled;

            if (absorbClip != null) absorbClip.SampleAnimation(animator.gameObject, 0f);

            SpriteRenderer sprite = visual.GetComponentInChildren<SpriteRenderer>();
            Vector3 pivot = sprite != null ? visual.InverseTransformPoint(sprite.bounds.center) : Vector3.zero;
            Vector3 pivotLocal = startLocalPosition + startRotation * Vector3.Scale(startScale, pivot);
            Vector3 visualOffset = (visual.parent != null ? visual.parent.TransformPoint(pivotLocal) : pivotLocal) - startPosition;
            Vector3 goal = center.position - visualOffset;
            goal.z = startPosition.z;
            Vector2 offset = startPosition - goal;
            float radius = offset.magnitude;
            float angle = Mathf.Atan2(offset.y, offset.x);
            float direction = Mathf.Cos(angle) < 0f ? -1f : 1f;
            float sweep = direction * turns * Mathf.PI * 2f;
            float roll = direction * rotations * 360f;
            float duration = Mathf.Max(0.01f, pullDuration);
            float elapsed = 0f;

            player.SetControlEnabled(false, true);
            player.Movement.enabled = false;
            rigid.linearVelocity = Vector2.zero;
            rigid.angularVelocity = 0f;
            rigid.simulated = false;
            animator.enabled = false;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                if (absorbClip != null) absorbClip.SampleAnimation(animator.gameObject, elapsed % absorbClip.length);
                float t = Mathf.Clamp01(elapsed / duration);
                float pull = DOVirtual.EasedValue(0f, 1f, t, pullEase);
                float spin = DOVirtual.EasedValue(0f, 1f, t, spinEase);
                float shrink = DOVirtual.EasedValue(0f, 1f, t, scaleEase);
                float twist = DOVirtual.EasedValue(0f, 1f, t, rotationEase);
                float current = angle + spin * sweep;

                player.transform.position = goal + new Vector3(Mathf.Cos(current), Mathf.Sin(current)) * (radius * (1f - pull));
                Vector3 scale = Vector3.LerpUnclamped(startScale, Vector3.zero, shrink);
                Quaternion rotation = startRotation * Quaternion.Euler(0f, 0f, roll * twist);

                visual.localScale = scale;
                visual.localRotation = rotation;
                visual.localPosition = pivotLocal - rotation * Vector3.Scale(scale, pivot);
                yield return null;
            }

            player.gameObject.SetActive(false);
            RestorePlayer(false);
            onAbsorbed.Invoke();
        }

        private void RestorePlayer(bool restorePosition)
        {
            if (target == null) return;

            if (restorePosition) target.transform.position = startPosition;
            
            visual.localScale = startScale;
            visual.localRotation = startRotation;
            visual.localPosition = startLocalPosition;
            animator.enabled = wasAnimatorEnabled;
            target.Movement.Rigid2D.simulated = wasSimulated;
            target.Movement.enabled = wasMovementEnabled;
            target.SetControlEnabled(true);
            target = null;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            RestorePlayer(true);
        }
    }
}