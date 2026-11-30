using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMarkerView : MonoBehaviour
{
    [SerializeField] Image frame;
    [SerializeField] Sprite idleFrame;
    [SerializeField] Sprite turnFrame;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text scoreText;

    public void Show(int playerIndex, int score, bool hasTurn)
    {
        frame.sprite = hasTurn ? turnFrame : idleFrame;
        nameText.text = GameTexts.PlayerName(playerIndex);
        scoreText.text = GameTexts.Points(score);
    }
}
