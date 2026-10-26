using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace sung_wook
{
    public class ScrollViewController : MonoBehaviour
    {
        private ScrollRect            _scrollRect;
        public float                  space = 5f;
        public GameObject             uiPrefab;
        public List<RectTransform>    uiObjects = new();

        private void Start()
        {
            _scrollRect = GetComponent<ScrollRect>();
        }

        private void Update()
        {
            if (Keyboard.current.tKey.wasPressedThisFrame)
            {
                AddNewUiObject();
            }
        }

        public void AddNewUiObject()
        {
            var newUi = Instantiate (uiPrefab, _scrollRect.content).GetComponent<RectTransform>();
            uiObjects.Add(newUi);

            float y = 0f;
            
            for (int i = 0; i < uiObjects.Count; i++)
            {
                uiObjects[i].anchoredPosition = new Vector2(0f, -y);
                y += uiObjects[i].sizeDelta.y + space;
            }
            
            _scrollRect.content.sizeDelta = new Vector2(_scrollRect.content.sizeDelta.x, y);
        }
    }   
}