using System.Collections;
using UnityEngine;

namespace sung_wook.References
{
    public class Portal : MonoBehaviour
    {
        [SerializeField] private GameObject GlassEffect;
        [SerializeField] private GameObject portal;
        [SerializeField] private Vector2 Max;
        [SerializeField] private GameObject Boom;
        [SerializeField] private AnimationClip Crack;

        [SerializeField] private float crackSpeed     = 1f;
        [SerializeField] private float crackScale     = 1.25f;
        [SerializeField] private float crackFadeTime  = 0.2f;

        [SerializeField] private GameObject revealTarget;
        [SerializeField] private float revealTime     = 0.45f;

        [SerializeField] private SpriteRenderer flash;
        [SerializeField] private float flashAlpha     = 0.7f;
        [SerializeField] private float flashTime      = 0.25f;

        private static readonly float[] CrackSoundTimes = { 0.126f, 0.516f, 0.878f, 0.969f };

        private void Start()
        {
            SetFlashAlpha(0f);
            StartCoroutine(PortalSequence());
        }

        IEnumerator PortalSequence()
        {
            GameObject Crack =Instantiate(GlassEffect, transform.position, Quaternion.identity);
            Crack.transform.localScale *= crackScale;

            float speed = Mathf.Max(0.01f, crackSpeed);
            var crackAnimator = Crack.GetComponentInChildren<Animator>();
            if (crackAnimator != null) crackAnimator.speed = speed;

            float crackLength = this.Crack != null ? this.Crack.length / speed : 0f;
            float fade        = Mathf.Min(crackFadeTime, crackLength);
            StartCoroutine(CrackSounds(crackLength));
            yield return new WaitForSeconds(crackLength - fade);
            yield return FadeOut(Crack, fade);
            Destroy(Crack);

            Instantiate(Boom, transform.position, Quaternion.identity);
            SoundManager.Instance.PlaySFX((int)SfxId.PortalBreak);
            if (flash != null)       StartCoroutine(Flash());

            if (revealTarget != null) StartCoroutine(Reveal());

            if (portal != null)
            {
                Instantiate(portal, transform.position, Quaternion.identity);
            }
        }

        private IEnumerator CrackSounds(float length)
        {
            float start = Time.time;

            foreach (float time in CrackSoundTimes)
            {
                yield return new WaitForSeconds(start + time * length - Time.time);

                SoundManager.Instance.PlaySFX((int)SfxId.PortalCrack);
            }
        }

        private IEnumerator FadeOut(GameObject target, float time)
        {
            var renderers = target.GetComponentsInChildren<SpriteRenderer>();
            var colors    = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) colors[i] = renderers[i].color;

            for (float t = 0f; t < time; t += Time.deltaTime)
            {
                float a = 1f - t / time;
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] == null) continue;
                    var c = colors[i]; c.a *= a; renderers[i].color = c;
                }
                yield return null;
            }
        }

        private IEnumerator Reveal()
        {
            Transform t      = revealTarget.transform;
            Vector3   target = t.localScale;

            t.localScale = Vector3.zero;
            revealTarget.SetActive(true);

            for (float time = 0f; time < revealTime; time += Time.deltaTime)
            {
                t.localScale = target * Easing.OutBack(time / revealTime);
                yield return null;
            }
            t.localScale = target;
        }

        private IEnumerator Flash()
        {
            for (float time = 0f; time < flashTime; time += Time.deltaTime)
            {
                SetFlashAlpha(flashAlpha * (1f - time / flashTime));
                yield return null;
            }
            SetFlashAlpha(0f);
        }

        private void SetFlashAlpha(float alpha)
        {
            if (flash == null) return;

            var c = flash.color; c.a = alpha; flash.color = c;
        }

        private void OnDrawGizmos()
        {
            Gizmos.DrawWireCube(transform.position, new Vector3(Max.x * 2f, Max.y * 2f, 0f));
        }
    }
}
