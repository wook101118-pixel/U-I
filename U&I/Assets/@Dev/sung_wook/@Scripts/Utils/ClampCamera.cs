using System;
using UnityEngine;

namespace sung_wook.Utils
{
    public class ClampCamera : MonoBehaviour
    {
        private Camera                _mainCamera;
        private Vector2               _minLimit;
        private Vector2               _maxLimit;
        [SerializeField]
        private float                 offset = 0.5f;
        [SerializeField]
        private Transform             target;

        private void Awake()
        {
            _mainCamera = Camera.main;
        }

        private void Start()
        {
            _minLimit = _mainCamera.ViewportToWorldPoint(new Vector2(0, 0));
            _maxLimit = _mainCamera.ViewportToWorldPoint(new Vector2(1, 1));
        }
    
        private void LateUpdate()
        {
            Vector3 position = target.position;
            position.x = Mathf.Clamp(position.x, _minLimit.x + offset, _maxLimit.x - offset);
            position.y = Mathf.Clamp(position.y, _minLimit.y + offset ,_maxLimit.y - offset);
            target.position = position;
        }
    
    }   
}
