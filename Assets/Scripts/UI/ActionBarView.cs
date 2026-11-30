using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActionBarView : MonoBehaviour
{
    [SerializeField] Button meditateButton;
    [SerializeField] Button passButton;
    [SerializeField] Button flipButton;
    [SerializeField] Button leftButton;
    [SerializeField] Button rightButton;
    [SerializeField] TMP_Text leftText;
    [SerializeField] TMP_Text rightText;

    public event Action MeditateClicked;
    public event Action PassClicked;
    public event Action FlipClicked;
    public event Action<BoardEnd> EndClicked;

    void Awake()
    {
        meditateButton.onClick.AddListener(() => MeditateClicked?.Invoke());
        passButton.onClick.AddListener(() => PassClicked?.Invoke());
        flipButton.onClick.AddListener(() => FlipClicked?.Invoke());
        leftButton.onClick.AddListener(() => EndClicked?.Invoke(BoardEnd.Left));
        rightButton.onClick.AddListener(() => EndClicked?.Invoke(BoardEnd.Right));
    }

    public void Show(IGameSession session, bool hasSelection)
    {
        meditateButton.interactable = session.CanMeditate;
        passButton.interactable = session.CanPass;
        flipButton.interactable = hasSelection;
        leftButton.interactable = hasSelection;
        rightButton.interactable = hasSelection;
        leftText.text = GameTexts.LeftEnd(session.Board);
        rightText.text = GameTexts.RightEnd(session.Board);
    }
}
