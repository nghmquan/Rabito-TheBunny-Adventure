using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    private int startLives = 3;
    private int maxLives = 5;

    private StateMachine stateMachine;
    private readonly Dictionary<GameState, IState> stateCache = new Dictionary<GameState, IState>();
    private readonly Stack<GameState> stateHistory = new Stack<GameState>();
    private bool hasEnteredInitialState;
    private bool isNavigatingBack;
    private bool isPaused;

    public event Action<bool> OnPauseChanged;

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
        if (Instance != this)
        {
            return;
        }

        stateMachine = new StateMachine();
        savedLives = startLives;
        savedScore = 0;
        highesMapUnlocked = 0;
        lives = savedLives;
    }

    private void Start()
    {
        if (Instance != this)
        {
            return;
        }

        if (!hasEnteredInitialState && SceneLoad.Instance != null)
        {
            EnterSceneState(SceneLoad.Instance.GetCurrentGameState());
        }
    }

    private void Update()
    {
        if (Instance != this)
        {
            return;
        }

        stateMachine?.UpdateState();
    }

    public GameState CurrentState
    {
        get
        {
            if (stateMachine != null && stateMachine.CurrentState is GameStateBase _state)
            {
                return _state.StateType;
            }

            return GameState.MAIN_MENU;
        }
    }

    public int Score => score;
    public int Lives => lives;
    public bool IsPaused => isPaused;

    public int CurrentLevelIndex
    {
        get { return SceneLoad.Instance != null ? SceneLoad.Instance.GetLevelIndex(CurrentState) : -1; }
    }

    public bool IsGameplayState()
    {
        return IsGameplayState(CurrentState);
    }

    public bool IsGameplayState(GameState _state)
    {
        return SceneLoad.Instance != null && SceneLoad.Instance.IsGameplayState(_state);
    }

    public bool IsLevelUnlocked(int _level)
    {
        return _level <= highesMapUnlocked;
    }

    public bool IsLevelOver()
    {
        return isLevelOver;
    }

    public bool CanOpenSetting()
    {
        if (CurrentState == GameState.MAIN_MENU)
        {
            return true;
        }

        return IsGameplayState() && !isLevelOver;
    }

    public void EnterSceneState(GameState _state)
    {
        if (hasEnteredInitialState && _state != CurrentState)
        {
            if (!isNavigatingBack)
            {
                stateHistory.Push(CurrentState);
            }
        }

        isNavigatingBack = false;
        hasEnteredInitialState = true;
        stateMachine.ChangeState(GetOrCreateState(_state));
    }

    private IState GetOrCreateState(GameState _state)
    {
        if (stateCache.TryGetValue(_state, out IState _cached))
        {
            return _cached;
        }

        IState created;
        switch (_state)
        {
            case GameState.MAIN_MENU:
                created = new MainMenuState(this);
                break;
            case GameState.LEVEL_LIST:
                created = new LevelListState(this);
                break;
            case GameState.END_GAME:
                created = new EndGameState(this);
                break;
            default:
                created = new GameplayState(this, _state);
                break;
        }

        stateCache[_state] = created;
        return created;
    }

    // ========== Game Flow Control ==========

    public void GoToMainMenu()
    {
        ResumeGame();
        stateHistory.Clear();
        isNavigatingBack = false;
        SceneLoad.Instance.LoadState(GameState.MAIN_MENU);
    }

    public void GoToPreviousState()
    {
        ResumeGame();

        GameState targetState = GameState.MAIN_MENU;
        while (stateHistory.Count > 0)
        {
            GameState candidate = stateHistory.Pop();
            if (candidate != CurrentState)
            {
                targetState = candidate;
                break;
            }
        }

        if (targetState == GameState.MAIN_MENU)
        {
            stateHistory.Clear();
        }

        isNavigatingBack = true;
        SceneLoad.Instance.LoadState(targetState);
    }

    public void GoToLevelList()
    {
        ResumeGame();
        SceneLoad.Instance.LoadState(GameState.LEVEL_LIST);
    }

    public void GoToEndGame()
    {
        ResumeGame();
        SceneLoad.Instance.LoadState(GameState.END_GAME);
    }

    public void SelectLevel(int _index)
    {
        if (isGameCompleted)
        {
            savedLives = startLives;
            savedScore = 0;
            isGameCompleted = false;
        }

        PlayLevel(_index);
    }

    public void PlayLevel(int _index)
    {
        if (!IsLevelUnlocked(_index))
        {
            Debug.Log($"Level {_index + 1} is not unlock.");
            return;
        }

        if (!SceneLoad.Instance.TryGetLevelState(_index, out GameState _levelState))
        {
            Debug.LogWarning($"GameState not found for level index: {_index}");
            return;
        }

        ResumeGame();
        SceneLoad.Instance.LoadState(_levelState);
    }

    public void RetryLevel()
    {
        PlayLevel(CurrentLevelIndex);
    }

    public void NextLevel()
    {
        int next = CurrentLevelIndex + 1;

        if (next >= SceneLoad.Instance.LevelCount)
        {
            GoToEndGame();
        }
        else
        {
            PlayLevel(next);
        }
    }

    public void PauseGame()
    {
        if (!IsGameplayState() || isPaused)
        {
            return;
        }

        isPaused = true;
        OnPauseChanged?.Invoke(true);
    }

    public void ResumeGame()
    {
        if (!isPaused)
        {
            return;
        }

        isPaused = false;
        OnPauseChanged?.Invoke(false);
    }

    public void QuitGame()
    {
        SceneLoad.Instance.QuitGame();
    }

    // ========== Gameplay State Logic ==========

    private UIGameplay GameplayUI
    {
        get { return UIManager.Instance != null ? UIManager.Instance.GetUI<UIGameplay>() : null; }
    }

    public void BeginLevel(int _coinCount)
    {
        bool isFirstLevel = CurrentLevelIndex == 0;
        lives = isFirstLevel ? startLives : savedLives;
        score = isFirstLevel ? 0 : savedScore;

        totalCoins = _coinCount;
        collectedCoins = 0;
        isLevelOver = false;

        UIGameplay gameplay = GameplayUI;
        if (gameplay != null)
        {
            gameplay.SetupHUD(lives, totalCoins);
            gameplay.UpdateScore(score);
        }
    }

    public void AddScore(int _score)
    {
        if (_score == 0)
        {
            return;
        }

        score += _score;
        UIGameplay gameplay = GameplayUI;
        if (gameplay != null)
        {
            gameplay.UpdateScore(score);
        }
    }

    public void CollectCoin()
    {
        collectedCoins++;
        UIGameplay gameplay = GameplayUI;
        if (gameplay != null)
        {
            gameplay.UpdateCoins(collectedCoins);
        }
    }

    public bool TryAddLife()
    {
        if (lives >= maxLives)
        {
            return false;
        }

        lives++;
        UIGameplay gameplay = GameplayUI;
        if (gameplay != null)
        {
            gameplay.UpdateLives(lives);
        }
        return true;
    }

    public bool LoseLife()
    {
        if (isLevelOver)
        {
            return false;
        }

        lives = Mathf.Max(0, lives - 1);
        UIGameplay gameplay = GameplayUI;
        if (gameplay != null)
        {
            gameplay.UpdateLives(lives);
        }

        if (lives > 0)
        {
            return true;
        }

        isLevelOver = true;
        SaveScoreData();
        GoToEndGame();

        return false;
    }

    public void TryFinishLevel(int _finishPoint)
    {
        if (isLevelOver)
        {
            return;
        }

        if (collectedCoins < totalCoins)
        {
            Debug.Log($"Chưa đủ Coin: {collectedCoins}/{totalCoins}");
            return;
        }

        isLevelOver = true;
        AddScore(_finishPoint);
        SaveScoreData();

        int current = CurrentLevelIndex;
        int lastIndex = SceneLoad.Instance.LevelCount - 1;

        savedLives = lives;
        savedScore = score;
        highesMapUnlocked = Mathf.Max(highesMapUnlocked, Mathf.Min(current + 1, lastIndex));

        if (current >= lastIndex)
        {
            isGameCompleted = true;
            GoToEndGame();
        }
        else
        {
            NextLevel();
        }
    }

    private void SaveScoreData()
    {
        PlayerData.SaveScore(score);
    }
}
