using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogSystem : MonoBehaviour
{
    [SerializeField]
    private Speaker[]        speakers;
    [SerializeField]   
    private DialogData[]     dialogs;
   
    [SerializeField]   
    private RectTransform    dialogPanel;
    [SerializeField]   
    private float            openTime = 0.25f;    
 
    [SerializeField] 
    private bool             isAutoStart = true;
    private bool             isFirst = true;
    private int              currentDialogIndex = -1;
    private int              currentSpeakerIndex = 0;
    private float            typingSpeed = 0.1f;
    private bool             isTypingEffect = false;
 
    private float            panelWidth;
    private Coroutine        dialogRoutine;
    
    private sung_wook.Player player;
    private bool             advanceRequested;
    private bool             isRunning;

    private void Awake()
    {
        panelWidth = dialogPanel.rect.width;      
        ResetSpeakers();
    }

    private void ResetSpeakers()
    {
        for (int i = 0; i < speakers.Length; ++i)
        {
            SetActiveObjects(speakers[i], false);

            Color color = speakers[i].spriteRenderer.color;
            color.a = 1f;
            speakers[i].spriteRenderer.color = color;
            speakers[i].spriteRenderer.gameObject.SetActive(true);
        }
    }

    private void Setup()
    {
        for (int i = 0; i < speakers.Length; ++i)
        {
            SetActiveObjects(speakers[i], false);
            speakers[i].spriteRenderer.gameObject.SetActive(true);
        }
    }

    public bool UpdateDialog()
    {
        if (isFirst == true)
        {
            BindInput();
            advanceRequested = false;
            isRunning = true;

            Setup();
            if (isAutoStart) SetNextDialog();
            isFirst = false;
            SoundManager.Instance.PlaySFX((int)SfxId.SignOpen);
        }

        if (ConsumeAdvance())
        {
            if (isTypingEffect == true)
            {
                CompleteDialog();
                return false;
            }

            if (dialogs.Length > currentDialogIndex + 1)
            {
                SetNextDialog();
            }
            else
            {
                ResetSpeakers();
                if (dialogRoutine != null)
                {
                    StopCoroutine(dialogRoutine);
                    dialogRoutine = null;
                }
                isFirst             = true;
                currentDialogIndex  = -1;
                currentSpeakerIndex = 0;
                isRunning           = false;
                SoundManager.Instance.PlaySFX((int)SfxId.SignClose);
                return true;
            }
        }

        return false;
    }

    private void BindInput()
    {
        if (player != null) return;

        player = FindFirstObjectByType<sung_wook.Player>();
        if (player != null && player.InputReader != null)
        {
            player.InputReader.OnInteractionKeyPressed += HandleInteractionKey;
        }
    }

    private void OnDestroy()
    {
        if (player != null && player.InputReader != null)
        {
            player.InputReader.OnInteractionKeyPressed -= HandleInteractionKey;
        }
    }

    private void HandleInteractionKey(bool pressed)
    {
        if (!pressed || !isRunning) return;

        if (player.CanControl && player.Interaction != null && player.Interaction.HasInteractableTarget) return;

        advanceRequested = true;
    }

    private bool ConsumeAdvance()
    {
        bool requested = advanceRequested;
        advanceRequested = false;
        return requested;
    }

    private void SetNextDialog()
    {
        SetActiveObjects(speakers[currentSpeakerIndex], false);

        currentDialogIndex++;
        currentSpeakerIndex = dialogs[currentDialogIndex].speakerIndex;

        SetActiveObjects(speakers[currentSpeakerIndex], true);

        if (dialogRoutine != null) StopCoroutine(dialogRoutine);
        dialogRoutine = StartCoroutine(PlayDialog());
    }

    private void SetActiveObjects(Speaker speaker, bool visible)
    {
        speaker.imageDialog.gameObject.SetActive(visible);
        speaker.textName.gameObject.SetActive(false);
        speaker.textDialogue.gameObject.SetActive(false);
        speaker.objectArrow.SetActive(false);

        Color color = speaker.spriteRenderer.color;
        color.a = visible == true ? 1 : 0.2f;
        speaker.spriteRenderer.color = color;
    }

    private IEnumerator PlayDialog()
    {
        isTypingEffect = true;

        Speaker s = speakers[currentSpeakerIndex];
        DialogData d = dialogs[currentDialogIndex];

        float minWidth = s.imageDialog.minWidth;    
        float t = 0f;
        SetPanelWidth(minWidth);

        while (t < openTime)
        {
            t += Time.deltaTime;
            float p = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / openTime), 3f);
            SetPanelWidth(Mathf.Lerp(minWidth, panelWidth, p));
            yield return null;
        }
        SetPanelWidth(panelWidth);

        s.textName.text = d.name;
        s.textName.gameObject.SetActive(true);

        s.textDialogue.text = d.dialogue;
        s.textDialogue.maxVisibleCharacters = 0;
        s.textDialogue.gameObject.SetActive(true);
        s.textDialogue.ForceMeshUpdate();

        int total = s.textDialogue.textInfo.characterCount;
        for (int i = 1; i <= total; ++i)
        {
            s.textDialogue.maxVisibleCharacters = i;
            yield return new WaitForSeconds(typingSpeed);
        }

        dialogRoutine = null;
        CompleteDialog();
    }

    private void CompleteDialog()
    {
        if (dialogRoutine != null)
        {
            StopCoroutine(dialogRoutine);
            dialogRoutine = null;
        }

        Speaker s = speakers[currentSpeakerIndex];
        DialogData d = dialogs[currentDialogIndex];

        SetPanelWidth(panelWidth);

        s.textName.text = d.name;
        s.textName.gameObject.SetActive(true);

        s.textDialogue.text = d.dialogue;
        s.textDialogue.maxVisibleCharacters = 99999;
        s.textDialogue.gameObject.SetActive(true);

        s.objectArrow.SetActive(true);
        isTypingEffect = false;
    }

    private void SetPanelWidth(float width)
    {
        dialogPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
    }
}

[System.Serializable]
public struct Speaker
{
    public SpriteRenderer spriteRenderer;
    public Image imageDialog;
    public TextMeshProUGUI textName;
    public TextMeshProUGUI textDialogue;
    public GameObject objectArrow;
}

[System.Serializable]
public struct DialogData
{
    public int speakerIndex;
    public string name;
    [TextArea(3, 5)]
    public string dialogue;
}