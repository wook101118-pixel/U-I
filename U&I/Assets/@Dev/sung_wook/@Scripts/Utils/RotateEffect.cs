using UnityEngine;

namespace sung_wook.Utils
{
    public class RotateEffect : MonoBehaviour
    {
        [SerializeField]
        private float rotateSpeed;
        [SerializeField]
        private bool isPlay = true;

        private void Update()
        {
            if (isPlay)
            {
                return;
            }
            
            transform.Rotate(Vector3.forward, rotateSpeed);
        }
    }   
}