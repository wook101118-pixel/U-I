using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random; 

public class Portal : MonoBehaviour, sung_wook.ICutsceneSkipTarget
{
    [SerializeField] private GameObject GlassEffect;
    [SerializeField] private GameObject portal;
    [SerializeField] private Vector2 Max; // 생성 범위 (가로, 세로)
    [SerializeField] private GameObject Boom;
    [SerializeField] private AnimationClip Crack;
    [SerializeField] private float crackSpeed = 1f;

    private const float SoundLength = 2.54f;

    private float CrackDuration => Crack.length / Mathf.Max(0.01f, crackSpeed);

    private bool opened;

    private void Awake()
    {
        Vector3 scale = transform.lossyScale;

        foreach (ParticleSystem particle in GetComponentsInChildren<ParticleSystem>(true))
        {
            if (particle.main.scalingMode != ParticleSystemScalingMode.Local) continue;
            particle.transform.localScale = Vector3.Scale(particle.transform.localScale, scale);
        }
    }

    private void Start()
    {
        if (opened) return;

        StartCoroutine(PortalSequence());
        StartCoroutine(PortalSequence1());
    }

    public void CompleteCutscene()
    {
        StopAllCoroutines();
        opened = true;

        if (GlassEffect != null) GlassEffect.SetActive(false);
        if (portal != null) portal.SetActive(true);
    }

    IEnumerator PortalSequence()
    {
        GlassEffect.SetActive(true);
        Animator crackAnimator = GlassEffect.GetComponentInChildren<Animator>();
        if (crackAnimator != null) crackAnimator.speed = crackSpeed;
        yield return new WaitForSeconds(CrackDuration);
        GlassEffect.SetActive(false);
        opened = true;
        
        if (Boom != null)
        {
            Boom.SetActive(true);
        }
        if (portal != null)
        {
            portal.SetActive(true);
        }
    }
    IEnumerator PortalSequence1()
    {
        float speed = CrackDuration / SoundLength;
        yield return new WaitForSeconds(0.32f * speed);
        SoundManager.Instance.PlaySound(SoundType.SFX,0);
        yield return new WaitForSeconds(0.99f * speed);
        SoundManager.Instance.PlaySound(SoundType.SFX,0);
        yield return new WaitForSeconds(0.92f * speed);
        SoundManager.Instance.PlaySound(SoundType.SFX,0);
        yield return new WaitForSeconds(0.23f * speed);
        SoundManager.Instance.PlaySound(SoundType.SFX,0);
        yield return new WaitForSeconds(0.08f * speed);
        SoundManager.Instance.PlaySound(SoundType.SFX,1);
    }


    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, new Vector3(Max.x * 2f, Max.y * 2f, 0f));
    }
}