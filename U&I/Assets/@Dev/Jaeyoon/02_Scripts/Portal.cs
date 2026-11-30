using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random; 

public class Portal : MonoBehaviour
{
    [SerializeField] private GameObject GlassEffect;
    [SerializeField] private GameObject portal;
    [SerializeField] private Vector2 Max; // 생성 범위 (가로, 세로)
    [SerializeField] private GameObject Boom;
    [SerializeField] private AnimationClip Crack;

    private void Start()
    {
        StartCoroutine(PortalSequence());
        StartCoroutine(PortalSequence1());
    }

    IEnumerator PortalSequence()
    {
        GameObject Crack =Instantiate(GlassEffect, transform.position, Quaternion.identity);
        yield return new WaitForSeconds(this.Crack.length);
        Destroy(Crack);
        
        Instantiate(Boom, transform.position, Quaternion.identity);
        if (portal != null)
        {
            Instantiate(portal, transform.position, Quaternion.identity);
        }
    }
    IEnumerator PortalSequence1()
    {
        yield return new WaitForSeconds(0.32f);
        SoundManager.Instance.PlaySound(SoundType.SFX,0);
        yield return new WaitForSeconds(0.99f);
        SoundManager.Instance.PlaySound(SoundType.SFX,0);
        yield return new WaitForSeconds(0.92f);
        SoundManager.Instance.PlaySound(SoundType.SFX,0);
        yield return new WaitForSeconds(0.23f);
        SoundManager.Instance.PlaySound(SoundType.SFX,0);
        yield return new WaitForSeconds(0.08f);
        SoundManager.Instance.PlaySound(SoundType.SFX,1);
    }


    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, new Vector3(Max.x * 2f, Max.y * 2f, 0f));
    }
}