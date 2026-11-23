using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PaticleMove : MonoBehaviour
{
    public Vector3 StartPos;
    public Vector3 EndPos;

    public float MoveTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(MoveParticleCor());
    }
    private IEnumerator MoveParticleCor()
    {
        float percent = 0;
        while (percent < 1f)
        {
            percent += Time.deltaTime * MoveTime;
            transform.position = Vector3.Lerp(StartPos, EndPos, percent);
            yield return null;
        }
    }
}
