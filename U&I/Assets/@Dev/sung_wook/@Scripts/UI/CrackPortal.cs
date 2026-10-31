using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CrackPortal : MonoBehaviour
{
    [SerializeField]
    private Image           portalEdge;
    [SerializeField]
    private UIShake         shake;
    [SerializeField]
    private RectTransform   maskArea;
    [SerializeField]
    private RawImage        binaryBG;
    [SerializeField]
    private Image           crackLine;
    [SerializeField]
    private Sprite[]        crackFrames;
    [SerializeField]
    private ParticleSystem  burst;
    [SerializeField]
    private float           fadeTime  = 0.05f;
    [SerializeField]
    private float           openTime  = 0.4f;
    [SerializeField]
    private Vector2         scroll    = new Vector2(0f, -0.3f);
    
    private bool            _opened   = false;
    
    [ContextMenu("Test Open")]
    private void TestOpen()
    {
        
        if (Application.isPlaying)
        {
            maskArea.localScale = Vector3.one;

            Open();
        }
    }

    private void Awake()
    {
        maskArea.localScale = Vector3.zero;
        crackLine.enabled = false;
        
        portalEdge.enabled = false;
    }

    private void Update()
    {
        Rect r = binaryBG.uvRect;
        r.position += scroll * Time.deltaTime;
        binaryBG.uvRect = r;
    }

    public void Open()
    {
        if (_opened)
        {
            return;
        }
        
        _opened = true;
        StartCoroutine(OpenRoutine());
    }

    private IEnumerator OpenRoutine()
    {   
        crackLine.enabled = true;
        if (burst != null)
        {
            burst.Play();
        }

        if (shake != null)
        {
            shake.Shake(0.5f, 25f);
        }

        foreach (var frame in crackFrames)
        {
            crackLine.sprite = frame;
            yield return new WaitForSeconds(fadeTime);
        }
        
        yield return new WaitForSecondsRealtime(0.12f);
        
        if (shake != null)
            shake.Shake(0.3f, 12f);

        if (burst != null)
            burst.Play();
        
        
        if (portalEdge != null)
            portalEdge.enabled = true;

        float elapsed = 0f;
        float duration = openTime;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            float s = Mathf.SmoothStep(0f, 1f, t);

            maskArea.localScale = Vector3.one * s;

            if (portalEdge != null)
                portalEdge.rectTransform.localScale = Vector3.one * s;

            yield return null;
        }

        maskArea.localScale = Vector3.one;

        if (portalEdge != null)
            portalEdge.rectTransform.localScale = Vector3.one;
        
        crackLine.enabled = false;
    }
}
