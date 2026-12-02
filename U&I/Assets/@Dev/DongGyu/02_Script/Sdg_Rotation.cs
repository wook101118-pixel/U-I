using System;
using UnityEngine;

public class Sdg_Rotation : MonoBehaviour
{
    [SerializeField] private float Angle = 0;
    [SerializeField] private float Speed = 6f;
    
    private void Update()
    {
        Angle += Speed * Time.deltaTime;
        gameObject.transform.rotation = Quaternion.Euler(0f, 0f, Angle);
    }
}
