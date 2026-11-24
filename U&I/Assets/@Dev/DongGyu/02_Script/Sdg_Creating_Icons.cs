using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

public class Sdg_Creating_Icons : MonoBehaviour
{
    public GameObject[] Icons = new GameObject[3];
    
    private void Awake()
    {
        for (int i = 0; i < 3; i++)
        {
            Icons[i].transform.localScale = new Vector3(0f,0f,0f);
        }
    }

    private void Start()
    {
    }

    

    public void CreateIcon()
    {
        for (int i = 0; i < 3; i++)
        {
            Icons[i].transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.3f).SetEase(Ease.OutBack);
        }
    }
}
