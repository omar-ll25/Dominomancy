using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialPanelView : MonoBehaviour
{
    const int WheelPageIndex = 1;
    const string SeenKey = "TutorialSeen";

    [SerializeField] GameController gameController;
    [SerializeField] TMP_Text pageText;
    [SerializeField] DominanceWheelView wheel;
    [SerializeField] Button previousButton;
    [SerializeField] Button nextButton;
    [SerializeField] TMP_Text nextText;
    [SerializeField] Button closeButton;

    string[] pages;
    int pageIndex;

    public bool WasSeen => PlayerPrefs.GetInt(SeenKey, 0) == 1;
    bool IsLastPage => pageIndex == pages.Length - 1;

    public event Action Closed;

    void Awake()
    {
        previousButton.onClick.AddListener(() => ShowPage(pageIndex - 1));
        nextButton.onClick.AddListener(ShowNextPage);
        closeButton.onClick.AddListener(Close);
    }

    public void Show()
    {
        pages = GameTexts.TutorialPages(gameController.TargetScore);
        gameObject.SetActive(true);
        ShowPage(0);
    }

    void Close()
    {
        PlayerPrefs.SetInt(SeenKey, 1);
        PlayerPrefs.Save();
        gameObject.SetActive(false);
        Closed?.Invoke();
    }

    void ShowNextPage()
    {
        if (IsLastPage)
        {
            Close();
        }
        else
        {
            ShowPage(pageIndex + 1);
        }
    }

    void ShowPage(int index)
    {
        pageIndex = index;
        pageText.text = pages[index];
        wheel.gameObject.SetActive(index == WheelPageIndex);
        previousButton.interactable = index > 0;
        nextText.text = IsLastPage ? GameTexts.Close : GameTexts.Next;
    }
}
