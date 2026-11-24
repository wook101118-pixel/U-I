using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class Sdg_DrawOpen : MonoBehaviour
{
    private Sdg_Creating_Icons SCR_Creating_Icons;
    [SerializeField] private RectTransform _rectTrm;

    private void Awake()
    {
        SCR_Creating_Icons =  GetComponentInChildren<Sdg_Creating_Icons>();
    }

    private void Start()
    {
    }

    private void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            transform.DOMoveX(transform.position.x + 330f, 1.2f);
            StartCoroutine(CreatingIcon());
        }
    }
    
    IEnumerator CreatingIcon()
    {
        yield return new WaitForSeconds(1.2f);
        SCR_Creating_Icons.CreateIcon();
    }
}
