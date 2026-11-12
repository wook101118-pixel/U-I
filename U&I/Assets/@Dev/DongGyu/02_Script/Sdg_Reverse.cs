using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Sdg_Reverse : MonoBehaviour
{
    private Rigidbody2D _rb;
    public float time;
    [SerializeField] private bool canUse;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (canUse && Keyboard.current.rKey.wasPressedThisFrame)
        {
            _rb.gravityScale = -1;
            StartCoroutine(Reverse());
        }
    }

    IEnumerator Reverse()
    {
        yield return new WaitForSeconds(time);
        _rb.gravityScale = 1;
    }
}
