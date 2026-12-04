using System.Collections;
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
        private UnityEvent   onAbsorbed = new();
  
        public UnityEvent    OnAbsorbed => onAbsorbed;
  
        private Player       target;
        private Transform    visual;
        private Animator     animator;
        private Vector3      startPosition;
        private Vector3      startScale;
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
            wasSimulated = rigid.simulated;
            wasMovementEnabled = player.Movement.enabled;
            wasAnimatorEnabled = animator.enabled;

            Vector3 visualOffset = visual.position - startPosition;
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
                float t = Mathf.Clamp01(elapsed / duration);
                float pull = t * t;

                player.transform.position = Vector3.Lerp(startPosition, center.position - visualOffset, pull);
                visual.localScale = Vector3.Lerp(startScale, Vector3.zero, pull);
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