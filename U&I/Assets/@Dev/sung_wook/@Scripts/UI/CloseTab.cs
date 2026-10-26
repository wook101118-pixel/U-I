using UnityEngine;
using UnityEngine.UI;

public class CloseTab : MonoBehaviour
{
    [SerializeField]
    private Button  closeButton;

    private void Awake()
    {
        closeButton.onClick.AddListener(() => Destroy(transform.parent.gameObject));
    }
}
