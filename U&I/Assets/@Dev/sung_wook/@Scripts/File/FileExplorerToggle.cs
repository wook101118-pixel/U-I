using sung_wook;
using UnityEngine;

public class FileExplorerToggle : MonoBehaviour
{
    [SerializeField]
    private GameObject          explorerRoot;
    [SerializeField]
    private Player              player;
    [SerializeField]
    private bool                lockPlayerWhileOpen = false;
    [SerializeField]
    private bool                startClosed = true;
    [SerializeField]
    private ExplorerWindow      window;

    private PlayerInputReader   inputReader;
    private PlayerAnimation     playerAnimation;
    private bool                lockedByExplorer;
    private bool                isOpen;
    private bool                revealPending;
    private int                 blockCount;

    public bool                 IsOpen    => isOpen;
    public bool                 IsBlocked => blockCount > 0;

    public void Block(bool block)
    {
        blockCount = Mathf.Max(0, blockCount + (block ? 1 : -1));
        if (IsBlocked && isOpen) Close();
    }

    private void Start()
    {
        if (player == null)
        {
            player = FindFirstObjectByType<Player>();
        }

        if (player == null || explorerRoot == null)
        {
            enabled = false;
            return;
        }

        if (startClosed && explorerRoot.activeSelf)
        {
            explorerRoot.SetActive(false);
        }

        isOpen          = explorerRoot.activeSelf;
        inputReader     = player.GetComponent<PlayerInputReader>();
        playerAnimation = player.GetComponentInChildren<PlayerAnimation>();
        inputReader.OnExplorerKeyPressed += HandleExplorerKey;
        player.Died += HandlePlayerDied;
    }

    private void OnDestroy()
    {
        if (inputReader != null)
        {
            inputReader.OnExplorerKeyPressed -= HandleExplorerKey;
        }

        if (player != null)
        {
            player.Died -= HandlePlayerDied;
        }
    }

    private void HandlePlayerDied()
    {
        Block(true);
    }

    private void HandleExplorerKey()
    {
        if (isOpen)
        {
            Close();
            return;
        }

        if (IsBlocked || !player.CanControl || (player.Linker != null && player.Linker.IsLinking))
        {
            return;
        }

        Open();
    }

    private void Update()
    {
        if (!revealPending) return;
        if (playerAnimation != null && !playerAnimation.ExplorerReady) return;

        Reveal();
    }

    public void Open()
    {
        if (window != null) window.FinishAnimation();

        isOpen = true;
        SoundManager.Instance.PlaySFX((int)SfxId.ExplorerOpen);

        if (lockPlayerWhileOpen)
        {
            player.SetControlEnabled(false, true);
            lockedByExplorer = true;
        }

        if (playerAnimation != null) playerAnimation.SetExplorerOpen(true);

        revealPending = true;
        if (playerAnimation == null) Reveal();
    }

    private void Reveal()
    {
        revealPending = false;
        explorerRoot.SetActive(true);

        if (window != null) window.PlayOpen(player.transform.position, player.Movement.FacingDirection);
    }

    public void Close()
    {
        isOpen = false;
        bool revealed = !revealPending;
        revealPending = false;

        if (lockedByExplorer)
        {
            player.SetControlEnabled(true);
            lockedByExplorer = false;
        }

        SoundManager.Instance.PlaySFX((int)SfxId.ExplorerClose);
        if (playerAnimation != null) playerAnimation.SetExplorerOpen(false);

        if (!revealed)
        {
            explorerRoot.SetActive(false);
            return;
        }

        if (window != null)
        {
            window.PlayClose(() =>
            {
                if (!isOpen) explorerRoot.SetActive(false);
            });
        }
        else
        {
            explorerRoot.SetActive(false);
        }
    }
}