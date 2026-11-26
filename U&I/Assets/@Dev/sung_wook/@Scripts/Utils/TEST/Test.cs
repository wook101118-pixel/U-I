using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test : MonoBehaviour
{
    [SerializeField]
    private BuildingConstruction wallObj;

    private void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            wallObj.SetBuilt(true);
        }
        else if (Keyboard.current.eKey.wasReleasedThisFrame)
        {
            wallObj.SetBuilt(false);
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            wallObj.SetDemolished(true);
        }
        else if (Keyboard.current.qKey.wasReleasedThisFrame)
        {
            wallObj.SetDemolished(false);
        }
    }
}
