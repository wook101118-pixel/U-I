using System;
using System.Collections;
using UnityEngine;

namespace sung_wook
{
    public class CameraFollowObject : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private Transform playerTransform;
        
        [Header("Flip Rotation Stats")]
        [SerializeField]
        private float flipYRotationTime = 0.5f;

        private Player player;

        private bool isFacingRigit;

        private void Awake()
        {
            if (playerTransform == null)
            {
                playerTransform = GameObject.Find("Player").transform;
            }

            player = playerTransform.gameObject.GetComponent<Player>();
        }

        private void Start()
        {
            float targetY = player.Renderer.IsFacingRight ? 0f : 180f;
            transform.rotation = Quaternion.Euler(0f, targetY, 0f);
        }

        private void Update()
        {
            transform.position = playerTransform.position;
        }

        public void CallTurn()
        {
            float targetY = player.Renderer.IsFacingRight ? 0f : 180f;

            LeanTween.cancel(gameObject);
            LeanTween.rotateY(gameObject, targetY, flipYRotationTime).setEaseOutCubic();
        }

        private IEnumerator FlipLerp()
        {
            float startRotation = transform.localEulerAngles.y;
            float endRotationAmount = DetermineEndRotation();
            float yRotation = 0f;

            float elapsedTime = 0f;

            while (elapsedTime < flipYRotationTime)
            {
                elapsedTime += Time.deltaTime;
                
                yRotation = Mathf.Lerp(startRotation, endRotationAmount, elapsedTime / flipYRotationTime);
                transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
                
                yield return null;
            }
        }

        private float DetermineEndRotation()
        {
            isFacingRigit = !isFacingRigit;

            if (isFacingRigit)
            {
                return 180f;
            }
            else
            {
                return 0f;
            }
        }
    }
}   