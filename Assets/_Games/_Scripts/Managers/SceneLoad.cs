using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : Singleton<SceneLoad>
{
    [Header("Name of sence")]
    [SerializeField] private string mainMenuScene = "Main Menu";
    [SerializeField] private string levelListScene = "Level List";
    [SerializeField] private string endScene = "End Game";
    [SerializeField] private string[] levelScenes;

    private const string LevelStatePrefix = "LEVEL_";

    public int LevelCount
    {
        get { return levelScenes != null ? levelScenes.Length : 0; }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene _scene, LoadSceneMode _mode)
    {
        if (Instance != this || GameManager.Instance == null)
        {
            return;
        }

        if (TryGetGameState(_scene.name, out GameState _state))
        {
            GameManager.Instance.EnterSceneState(_state);
        }
        else
        {
            Debug.LogWarning($"No GameState found correspoding to the scene: {_scene.name}");
        }
    }

    public bool IsMainMenu(string _sceneName)
    {
        return _sceneName == mainMenuScene;
    }

    public bool IsLevelList(string _sceneName)
    {
        return _sceneName == levelListScene;
    }

    public bool IsEndScene(string _sceneName)
    {
        return _sceneName == endScene;
    }

    public int GetLevelIndex(string _sceneName)
    {
        return levelScenes != null ? Array.IndexOf(levelScenes, _sceneName) : -1;
    }

    public int GetLevelIndex(GameState _state)
    {
        string stateName = _state.ToString();
        if (!stateName.StartsWith(LevelStatePrefix))
        {
            return -1;
        }

        if (int.TryParse(stateName.Substring(LevelStatePrefix.Length), out int _levelNumber) && _levelNumber > 0)
        {
            return _levelNumber - 1;
        }

        return -1;
    }

    public bool IsGameplayState(GameState _state)
    {
        return GetLevelIndex(_state) >= 0;
    }

    public bool TryGetLevelState(int _levelIndex, out GameState _state)
    {
        _state = default;
        if (_levelIndex < 0 || _levelIndex >= LevelCount)
        {
            return false;
        }

        return Enum.TryParse($"{LevelStatePrefix}{_levelIndex + 1}", out _state);
    }

    public bool TryGetGameState(string _sceneName, out GameState _state)
    {
        if (IsMainMenu(_sceneName))
        {
            _state = GameState.MAIN_MENU;
            return true;
        }

        if (IsLevelList(_sceneName))
        {
            _state = GameState.LEVEL_LIST;
            return true;
        }

        if (IsEndScene(_sceneName))
        {
            _state = GameState.END_GAME;
            return true;
        }

        int levelIndex = GetLevelIndex(_sceneName);
        if (levelIndex >= 0 && TryGetLevelState(levelIndex, out _state))
        {
            return true;
        }

        _state = default;
        return false;
    }

    public GameState GetCurrentGameState()
    {
        if (TryGetGameState(SceneManager.GetActiveScene().name, out GameState _state))
        {
            return _state;
        }

        return GameState.MAIN_MENU;
    }

    public void LoadState(GameState _state)
    {
        string sceneName = GetSceneName(_state);
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning($"Scene for GameState not found: {_state}");
            return;
        }

        Load(sceneName);
    }

    public string GetSceneName(GameState _state)
    {
        switch (_state)
        {
            case GameState.MAIN_MENU:
                return mainMenuScene;
            case GameState.LEVEL_LIST:
                return levelListScene;
            case GameState.END_GAME:
                return endScene;
            default:
                int levelIndex = GetLevelIndex(_state);
                if (levelIndex >= 0 && levelIndex < LevelCount)
                {
                    return levelScenes[levelIndex];
                }
                return null;
        }
    }

    private void Load(string _sceneName)
    {
        SceneManager.LoadScene(_sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
