using System;
using UnityEngine;

public class Sdg_Rotation : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private float pauseTime = 1f;

    private float angle = 0f;
    private float nextStopAngle = 180f;
    private float pauseTimer = 0f;

    private void Update()
    {
        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.deltaTime;
            return;
        }

        angle += speed * Time.deltaTime;

        if (angle >= nextStopAngle)
        {
            angle = nextStopAngle; 
            nextStopAngle += 180f;
            pauseTimer = pauseTime;
        }

        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
