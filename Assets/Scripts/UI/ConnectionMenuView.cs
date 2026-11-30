using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConnectionMenuView : MonoBehaviour
{
    [SerializeField] TMP_Text statusText;
    [SerializeField] Button searchButton;

    public event Action SearchClicked;

    void Awake()
    {
        searchButton.onClick.AddListener(() => SearchClicked?.Invoke());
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

    void Show(string message, bool canSearch)
    {
        statusText.text = message;
        searchButton.interactable = canSearch;
        gameObject.SetActive(true);
    }
}
