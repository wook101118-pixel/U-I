using UnityEngine;
using UnityEngine.InputSystem;

namespace sung_wook.Utils
{
    public class ObjectDetector : MonoBehaviour
    {
        [SerializeField]
        private string objectTag;
        private Camera _mainCamera;
        private Vector2 _screenPosition;

        private void Awake()
        {
            _mainCamera = Camera.main;
        }
        
        public void OnPoint(InputAction.CallbackContext context)
        {
            _screenPosition = context.ReadValue<Vector2>();
        }
        
        public void OnClick(InputAction.CallbackContext context)
        {
            if (!context.performed)            return;
            if (!context.ReadValueAsButton())  return;
            
            Ray ray = _mainCamera.ScreenPointToRay(_screenPosition);
            
            var result = Physics2D.Raycast(ray.origin, ray.direction, Mathf.Infinity);
            
            if (result.collider != null && !string.IsNullOrEmpty(objectTag))
            {
                if (result.collider.CompareTag(objectTag))
                {
                    Debug.Log("HI");
                }
            }
        }
    }
}