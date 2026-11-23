using System;
using UnityEngine;

namespace sung_wook
{
    public class PlayerCameraController : MonoBehaviour
    {
        [SerializeField] 
        private Transform cameraPoint;
        [SerializeField]
        private float maxDownDistance;
        [SerializeField, Range(0f, 1f)]
        private float moveDownSpeed;
        [SerializeField]
        private LayerMask groundLayer;


        private void FixedUpdate()
        {
            if (CheckGroundDistance() < 10)
            {
                cameraPoint.position = Vector2.Lerp(cameraPoint.position, 
                    new Vector2(cameraPoint.position.x,cameraPoint.position.y - maxDownDistance), Time.deltaTime * moveDownSpeed);
            }
        }


        private float CheckGroundDistance()
        {
            var groundCollider = Physics2D.Raycast(cameraPoint.position, Vector2.down, groundLayer);

            if (groundCollider.collider != null)
            {
                return groundCollider.distance;
            }
            else
            {
                return Mathf.Infinity;
            }
        }
    }
}