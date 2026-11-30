using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoundEndPanelView : MonoBehaviour
{
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text detailText;
    [SerializeField] TMP_Text buttonText;
    [SerializeField] Button continueButton;

    public event Action ContinueClicked;

    void Awake()
    {
        continueButton.onClick.AddListener(() => ContinueClicked?.Invoke());
    }

    public void Show(RoundResult result, Match match)
    {
        titleText.text = GameTexts.RoundTitle(result, match.IsOver);
        detailText.text = GameTexts.RoundDetail(result, match);
        buttonText.text = match.IsOver ? GameTexts.NewMatch : GameTexts.NextRound;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
