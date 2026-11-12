using System;
using UnityEngine;

public class Sdg_Rotation : MonoBehaviour
{
    [SerializeField] private float Angle = 0;
    
    private void Update()
    {
        Angle += 0.1f;
        gameObject.transform.rotation = Quaternion.Euler(0f, 0f, Angle);
    }
}
