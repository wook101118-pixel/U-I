using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FIleObjectKeycap : MonoBehaviour
{
    [SerializeField]
    private Image[] images;
    [SerializeField]
    private float timeOffset;

    private int currentIndex;

    public int CurrentIndex
    {
        get => currentIndex;
        set
        {
            if (value < imageCount - 1)
            {
                currentIndex = value;
            }
            else
            {
                currentIndex = 0;
            }
        }
    }
    private int imageCount;

    private void OnEnable()
    {
        StartCoroutine(nameof(Process));
        imageCount = images.Length;
        CurrentIndex = 0;
    }

    private void OnDisable()
    {
        StopCoroutine(nameof(Process));
        imageCount = 0;
        CurrentIndex = 0;
    }

    private IEnumerator Process()
    {
        while (true)
        {

        }
    }
}
