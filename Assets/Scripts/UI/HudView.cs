using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HudView : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text turnText;
    [SerializeField] TMP_Text infoText;
    [SerializeField] TMP_Text rivalText;
    [SerializeField] RectTransform rivalContainer;
    [SerializeField] GameObject tileBackPrefab;
    [SerializeField] TMP_Text poolText;
    [SerializeField] GameObject poolStack;
    [SerializeField] PlayerMarkerView[] playerMarkers;

    readonly List<GameObject> rivalTiles = new List<GameObject>();

    public void Show(IGameSession session, int rivalIndex)
    {
        int rivalCount = session.GetHandCount(rivalIndex);
        scoreText.text = GameTexts.RoundInfo(session);
        turnText.text = GameTexts.Turn(session);
        rivalText.text = rivalCount.ToString();
        poolText.text = session.PoolCount.ToString();
        poolStack.SetActive(session.PoolCount > 0);
        ShowRivalTiles(rivalCount);
        ShowPlayerMarkers(session);
    }

    void ShowPlayerMarkers(IGameSession session)
    {
        for (int i = 0; i < playerMarkers.Length; i++)
        {
            playerMarkers[i].Show(i, session.GetScore(i), i == session.CurrentPlayerIndex);
        }
    }

    public void ShowInfo(string info)
    {
        infoText.text = info;
    }

    void ShowRivalTiles(int count)
    {
        while (rivalTiles.Count < count)
        {
            rivalTiles.Add(Instantiate(tileBackPrefab, rivalContainer));
        }
        for (int i = 0; i < rivalTiles.Count; i++)
        {
            rivalTiles[i].SetActive(i < count);
        }
    }
}
