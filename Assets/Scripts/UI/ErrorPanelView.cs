using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ErrorPanelView : MonoBehaviour
{
    [SerializeField] TMP_Text messageText;
    [SerializeField] Button closeButton;

    void Awake()
    {
        closeButton.onClick.AddListener(Hide);
    }

    public void Show(string message)
    {
        messageText.text = message;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
