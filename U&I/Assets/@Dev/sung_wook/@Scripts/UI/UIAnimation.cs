using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIAnimation : MonoBehaviour
{
    [SerializeField]
    private Image targetImage;
    
    [SerializeField]
    private Sprite[] sprites;
    
    [SerializeField]
    private float interval = 0.5f;

    private int index = 0;

    public int Index
    {
        get => index;
        set
        {
            if (value > SpriteCount - 1)
            {
                index = 0;
            }
            else
            {
                index = value;
            }
        }
    }

    public int SpriteCount => sprites.Length;
    
    private Coroutine animCouroutine;

    private void OnEnable()
    {
        animCouroutine = StartCoroutine(AnimationCoroutine());
    }

    private void OnDisable()
    {
        StopCoroutine(animCouroutine);
    }

    private IEnumerator AnimationCoroutine()
    {
        while (true)
        {
            targetImage.sprite = sprites[index];
            Index++;
            yield return new WaitForSeconds(interval);
        }
    }
}
