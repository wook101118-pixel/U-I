using System;
using UnityEngine;

public class Sdg_DeadZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Plyer dead");
        }
    }
}
