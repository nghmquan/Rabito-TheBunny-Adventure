using System;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    private int startLives = 3;
    private int maxLives = 5;

    [SerializeField] private bool showResultPannelOnWin = false;
    [SerializeField] private bool goToEndSceneOnLose = true;

    private int lives;
    private int score;
    private int savedLives;
    private int savedScore;
    private int highesMapUnlocked;

    private int totalCoins;
    private int collectedCoins;
    private bool isLevelOver;
    private bool isGameCompleted;

    protected override void Awake()
    {
        base.Awake();
        if(Instance != this)
        {
            return;
        }

        savedLives = startLives;
        savedScore = 0;
        highesMapUnlocked = 0;
        lives = savedLives;
    }

    public int Score
    {
        get {  return score; }
    }

    public int Lives
    {
        get { return lives; }
    }

    public bool IsLevelUnlocked(int _level)
    {
        return _level <= highesMapUnlocked;
    }

    public bool IsLevelOver()
    {
        return isLevelOver;
    }

    // Chọn Level
    public void PlayLevel(int _index)
    {
        if (!IsLevelUnlocked(_index))
        {
            Debug.Log($"Level {_index + +1} chưa mở khóa.");
            return;
        }

        SceneLoad.Instance.LoadLevelScene(_index);
    }

    public void ReSelectLevel(int _index)
    {
        if (isGameCompleted)
        {
            savedScore = 0;
        }

        PlayLevel(_index);
    }

    public void RetryLevel()
    {
        PlayLevel(SceneLoad.Instance.CurrentLevelIndex());
    }

    public void NextLevel()
    {
        int next = SceneLoad.Instance.CurrentLevelIndex() + 1;

        if(next >= SceneLoad.Instance.LevelCount)
        {
            SceneLoad.Instance.LoadEndScene();
        }
        else
        {
            PlayLevel(next);
        }
    }

    public void BeginLevel(int _coinCount)
    {
        // Level 1 luôn bắt đầu mới, level khác lấy giá trị mang theo
        bool isFirstLevel = SceneLoad.Instance.CurrentLevelIndex() == 0;
        lives = isFirstLevel ? startLives : savedLives;
        score = isFirstLevel ? 0 : savedScore;

        totalCoins = _coinCount;
        collectedCoins = 0;
        isLevelOver = false;

        UIManager.Instance.SetupHUD(lives, totalCoins);
        UIManager.Instance.UpdateScore(score);
    }

    public void AddScore(int _score)
    {
        if(_score == 0)
        {
            return;
        }

        score += _score;
        UIManager.Instance.UpdateScore(score);
    }

    public void CollectCoin()
    {
        collectedCoins++;
        UIManager.Instance.UpdateCoins(collectedCoins);
    }

    // Trả về false nếu đã đầy mạng
    public bool TryAddLife()
    {
        if(lives >= maxLives)
        {
            return false;
        }

        lives++;
        UIManager.Instance.UpdateLive(lives);
        return true;
    }

    // Trả về true nếu còn mạng để hồi sing
    public bool LoseLife()
    {
        if (isLevelOver)
        {
            return false;
        }

        lives = Mathf.Max(0, lives - 1);
        UIManager.Instance.UpdateLive(lives);
    
        if(lives > 0)
        {
            return true;
        }

        isLevelOver = true;
        SaveScoreData();

        if (goToEndSceneOnLose)
        {
            SceneLoad.Instance.LoadEndScene();
        }
        else
        {
            Time.timeScale = 0;
            UIManager.Instance.ShowLosePannel(score);
        }

        return false;
    }

    public void TryFinishLevel(int _finishPoint)
    {
        if (isLevelOver)
        {
            return;
        }

        if(collectedCoins < totalCoins)
        {
            Debug.Log($"Chưa đủ Coin: {collectedCoins}/{totalCoins}");
            return;
        }

        isLevelOver = true;
        AddScore(_finishPoint);
        SaveScoreData();

        int current = SceneLoad.Instance.CurrentLevelIndex();
        int lastIndex = SceneLoad.Instance.LevelCount - 1;

        // TODO DATA: lưu lives, score, level đã mở khóa tại đây
        savedLives = lives;
        savedScore = score;
        highesMapUnlocked = Mathf.Max(highesMapUnlocked, Mathf.Min(current + 1, lastIndex));
        
        if(current >= lastIndex)
        {
            isGameCompleted = true;
            SceneLoad.Instance.LoadEndScene();
        }
        else if (showResultPannelOnWin)
        {
            Time.timeScale = 0f;
            UIManager.Instance.ShowResultPannel(score);
        }
        else
        {
            NextLevel();
        }
    }

    private void SaveScoreData()
    {
        PlayerData data = FindAnyObjectByType<PlayerData>();

        if(data == null)
        {
            Debug.LogWarning("Không tìm thấy PlayerData, điểm chưa được lưu");
            return;
        }

        data.SaveScore(score);
    }
}
