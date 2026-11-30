using TMPro;
using UnityEngine;

public class DominanceWheelView : MonoBehaviour
{
    [SerializeField] TMP_Text listText;

    void OnEnable()
    {
        listText.text = GameTexts.DominanceList(new DominomancyRules());
    }
}
