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

    public void Show(RoundResult result, IGameSession session)
    {
        titleText.text = GameTexts.RoundTitle(result, session.IsOver);
        detailText.text = GameTexts.RoundDetail(result, session);
        buttonText.text = session.IsOver ? GameTexts.NewMatch : GameTexts.NextRound;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
