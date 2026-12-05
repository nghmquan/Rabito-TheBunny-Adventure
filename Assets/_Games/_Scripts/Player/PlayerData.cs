using UnityEngine;

public class PlayerData : MonoBehaviour
{
    private const string LastScoreKey = "LastScore";
    private const string BestScoreKey = "BestScore";

    public static int LastScore
    {
        get { return PlayerPrefs.GetInt(LastScoreKey, 0); }
    }

    public static int BestScore
    {
        get { return PlayerPrefs.GetInt(BestScoreKey, 0); }
    }

    public void SaveScore(int _score)
    {
        PlayerPrefs.SetInt(LastScoreKey, _score);

        if(_score > BestScore)
        {
            PlayerPrefs.SetInt(BestScoreKey, _score);
        }

        PlayerPrefs.Save();
    }

    [ContextMenu("Xóa điểm đã lưu")]
    private void DeleteScore()
    {
        PlayerPrefs.DeleteKey(LastScoreKey);
        PlayerPrefs.DeleteKey(BestScoreKey);
        PlayerPrefs.Save();
        Debug.Log("[PlayerData] Đã xóa điểm");
    }
}
