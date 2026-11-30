using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FIleObjectKeycap : MonoBehaviour
{
    [SerializeField]
    private Image[] images;
    [SerializeField]
    private float timeOffset;
    [SerializeField]
    private RectTransform label;

    private int currentIndex;

    public int CurrentIndex
    {
        get => currentIndex;
        set
        {
            if (value < imageCount)
            {
                currentIndex = value;
            }
            else
            {
                currentIndex = 0;
            }

            Refresh();
        }
    }
    private int imageCount;
    private Vector2 labelOffset;

    private void Awake()
    {
        if (label != null && images.Length > 0)
        {
            labelOffset = label.anchoredPosition - images[0].rectTransform.anchoredPosition;
        }
    }

    private void OnEnable()
    {
        imageCount = images.Length;
        CurrentIndex = 0;
        StartCoroutine(nameof(Process));
    }

    private void OnDisable()
    {
        StopCoroutine(nameof(Process));
    }

    private IEnumerator Process()
    {
        var wait = new WaitForSeconds(timeOffset);

        while (true)
        {
            yield return wait;
            CurrentIndex++;
        }
    }

    private void Refresh()
    {
        if (imageCount == 0)
        {
            return;
        }

        for (int i = 0; i < imageCount; i++)
        {
            images[i].enabled = i == currentIndex;
        }

        if (label != null)
        {
            label.anchoredPosition = images[currentIndex].rectTransform.anchoredPosition + labelOffset;
        }
    }
}
