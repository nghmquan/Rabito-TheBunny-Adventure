using TMPro;
using UnityEngine;

public class EndgameHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text totalScoreText;
    [SerializeField] private TMP_Text bestScoreText;

    private void OnEnable()
    {
        ShowScore();
    }

    private void ShowScore()
    {
        if(totalScoreText != null)
        {
            totalScoreText.text = PlayerData.LastScore.ToString("D8");
        }

        if(bestScoreText != null)
        {
            bestScoreText.text = PlayerData.BestScore.ToString("D8");
        }
    }
}
