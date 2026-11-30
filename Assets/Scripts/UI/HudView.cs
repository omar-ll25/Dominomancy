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

    readonly List<GameObject> rivalTiles = new List<GameObject>();

    public void Show(Match match, int rivalIndex)
    {
        int rivalCount = match.GetPlayer(rivalIndex).Hand.Count;
        scoreText.text = GameTexts.Score(match);
        turnText.text = GameTexts.Turn(match.CurrentPlayerIndex);
        rivalText.text = GameTexts.RivalHand(rivalIndex, rivalCount);
        poolText.text = GameTexts.Pool(match.PoolCount);
        poolStack.SetActive(match.PoolCount > 0);
        ShowRivalTiles(rivalCount);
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
