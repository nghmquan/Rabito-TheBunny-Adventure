using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameplayHUD : MonoBehaviour
{
    [Header("Life and Coin")]
    [SerializeField] private Image[] lifeImage;
    [SerializeField] private Image[] coinImage;
    [SerializeField, Range(0f, 1f)] private float empytAlpha = 0.5f;

    [Header("Text point")]
    [SerializeField] private TMP_Text pointText;

    private int totalCoins;

    public void SetUp(int _lives, int _totalCoins)
    {
        if(_totalCoins > coinImage.Length)
        {
            Debug.LogWarning($"Level có {_totalCoins} Coin nhưng UI chỉ có {coinImage.Length} Image");
        }

        totalCoins = _totalCoins;

        // Hiện đúng số Coin của Level
        for (int index = 0; index < coinImage.Length; index++)
        {
            coinImage[index].gameObject.SetActive(index < totalCoins);
        }

        SetCollected(0);
        SetLives(_lives);
    }

    public void SetLives(int _lives)
    {
        for(int index = 0; index < lifeImage.Length; index++)
        {
            lifeImage[index].gameObject.SetActive(index < _lives);
        }
    }

    public void SetCollected(int _collected)
    {
        for(int index = 0; index < coinImage.Length; index++)
        {
            Color color = coinImage[index].color;
            color.a = index < _collected ? 1f : empytAlpha;
            coinImage[index].color = color;
        }
    }

    public void SetScore(int _score)
    {
        if(pointText != null)
        {
            pointText.text = _score.ToString("D8");
        }
    }
}
