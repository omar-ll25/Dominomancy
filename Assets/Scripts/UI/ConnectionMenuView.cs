using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConnectionMenuView : MonoBehaviour
{
    [SerializeField] TMP_Text statusText;
    [SerializeField] Button searchButton;
    [SerializeField] Button howToPlayButton;
    [SerializeField] Button domainsButton;
    [SerializeField] InfoPanelView domainsPanel;
    [SerializeField] TutorialPanelView tutorialPanel;
    [SerializeField] Button cancelButton;

    bool canSearch = true;
    bool isTutorialForced;

    public event Action SearchClicked;
    public event Action CancelClicked;

    void Awake()
    {
        searchButton.onClick.AddListener(() => SearchClicked?.Invoke());
        cancelButton.onClick.AddListener(() => CancelClicked?.Invoke());
        domainsButton.onClick.AddListener(domainsPanel.Show);
        howToPlayButton.onClick.AddListener(tutorialPanel.Show);
        tutorialPanel.Closed += OnTutorialClosed;
    }

    void Start()
    {
        if (!tutorialPanel.WasSeen)
        {
            isTutorialForced = true;
            tutorialPanel.Show();
            UpdateButtons();
        }
    }

    public void ShowIdle(string message)
    {
        Show(message, true);
    }

    public void ShowSearching(string message)
    {
        Show(message, false);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    void Show(string message, bool isIdle)
    {
        statusText.text = message;
        canSearch = isIdle;
        UpdateButtons();
        gameObject.SetActive(true);
    }

    void OnTutorialClosed()
    {
        isTutorialForced = false;
        UpdateButtons();
    }

    void UpdateButtons()
    {
        bool isInteractable = canSearch && !isTutorialForced;
        searchButton.interactable = isInteractable;
        howToPlayButton.interactable = isInteractable;
        domainsButton.interactable = isInteractable;
        searchButton.gameObject.SetActive(canSearch);
        cancelButton.gameObject.SetActive(!canSearch);
    }
}
