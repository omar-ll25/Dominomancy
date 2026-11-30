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
    [SerializeField] TMP_Text statsText;

    public event Action ContinueClicked;

    void Awake()
    {
        continueButton.onClick.AddListener(() => ContinueClicked?.Invoke());
    }

    public void Show(RoundResult result, IGameSession session, RoundTelemetry telemetry)
    {
        titleText.text = GameTexts.RoundTitle(result, session.IsOver);
        detailText.text = GameTexts.RoundDetail(result, session);
        statsText.text = GameTexts.RoundStats(telemetry);
        buttonText.text = session.IsOver ? GameTexts.NewMatch : GameTexts.NextRound;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
