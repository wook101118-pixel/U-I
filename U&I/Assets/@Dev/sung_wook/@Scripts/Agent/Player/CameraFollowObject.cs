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

        private Coroutine turnCoroutine;

        private Player player;

        private bool isFacingRigit;

        private void Awake()
        {
            player = playerTransform.gameObject.GetComponent<Player>();
        }

        private void Start()
        {
            isFacingRigit = player.Renderer.IsFacingRight;
        }

        private void Update()
        {
            transform.position = playerTransform.position;
        }

        public void CallTurn()
        {
            turnCoroutine = StartCoroutine(FlipLerp());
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