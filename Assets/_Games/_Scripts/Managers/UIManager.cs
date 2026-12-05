using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : Singleton<UIManager>
{
    [Header("UI theo scence")]
    [SerializeField] private GameObject menuUI;
    [SerializeField] private GameObject levelListUI;
    [SerializeField] private GameObject gameplayerUI;
    [SerializeField] private GameObject endUI;
    [SerializeField] private GameObject backgroundUI;

    [Header("Gameplay HUD")]
    [SerializeField] private GameplayHUD gameplayHUD;

    [Header("Panel")]
    [SerializeField] private GameObject settingPannel;
    [SerializeField] private GameObject creditsPannel;

    [Header("Setting")]
    [SerializeField] private GameObject settingRetryButton;
    [SerializeField] private GameObject settingCreditsButton;


    [Header("Button của các level")]
    [SerializeField] private Button[] levelButtons;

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
        if (Instance != this)
        {
            return;
        }

        SceneLoad loader = SceneLoad.Instance;
        bool isLevelList = loader.IsLevelList(_scene.name);
        bool isGameplayer = loader.GetLevelIndex(_scene.name) >= 0;

        SetActivate(menuUI, loader.IsMainMenu(_scene.name));
        SetActivate(levelListUI, isLevelList);
        SetActivate(gameplayerUI, loader.GetLevelIndex(_scene.name) >= 0);
        SetActivate(endUI, loader.IsEndScene(_scene.name));
        SetActivate(backgroundUI, !isGameplayer);

        SetActivate(settingPannel, false);
        SetActivate(creditsPannel, false);

        if (isLevelList)
        {
            RefreshLevelButtons();
        }
    }

    private void RefreshLevelButtons()
    {
        for(int index = 0; index < levelButtons.Length; index++)
        {
            if (levelButtons[index] == null) 
            {
                continue;
            }

            GameObject buttonObject = levelButtons[index].gameObject;
            buttonObject.SetActive(true);

            // CanvaGroup làm mờ cả nút lẫn chữ/hình con
            if(!buttonObject.TryGetComponent(out CanvasGroup group))
            {
                group = buttonObject.AddComponent<CanvasGroup>();
            }

            bool unlocked = GameManager.Instance.IsLevelUnlocked(index);
            group.alpha = unlocked ? 1f : 0.5f;
            group.blocksRaycasts = unlocked;
        }
    }

    // ========== HUD ==========
    public void SetupHUD(int _lives, int _totalCoins)
    {
        if(gameplayHUD != null)
        {
            gameplayHUD.SetUp(_lives, _totalCoins);
        }
    }

    public void UpdateLive(int _lives)
    {
        if(gameplayHUD != null)
        {
            gameplayHUD.SetLives(_lives);
        }
    }

    public void UpdateCoins(int _collected)
    {
        if(gameplayHUD != null)
        {
            gameplayHUD.SetCollected(_collected);
        }
    }

    public void UpdateScore(int _score)
    {
        if(gameplayHUD != null)
        {
            gameplayHUD.SetScore(_score);
        }
    }

    public void ShowLosePannel(int _score)
    {
        SetActivate(settingPannel, false);

    }

    public void ShowResultPannel(int _result)
    {
        SetActivate(settingPannel, false);
    }

    // ========== Gán vào On Click của Button. Context Menu dùng để test khi chưa có UI ==========

    [ContextMenu("Start Game")]
    public void OnStartGame()
    {
        SceneLoad.Instance.LoadLevelList();
    }

    public void OnSelectLevel(int _index)
    {
        GameManager.Instance.ReSelectLevel(_index);
    }

    [ContextMenu("Test chọn level 1")]
    private void TestSelectFirstLevel()
    {
        OnSelectLevel(0);
    }

    [ContextMenu("Open setting")]
    public void OnOpenSetting()
    {
        bool inGameplay = SceneLoad.Instance.CurrentLevelIndex() >= 0;
        bool inMainMenu = SceneLoad.Instance.IsMainMenu(SceneManager.GetActiveScene().name);

        // Đang hiện pannel thắng/thua khi không mở setting
        if(inGameplay && GameManager.Instance.IsLevelOver())
        {
            return;
        }

        SetActivate(settingRetryButton, inGameplay);
        //SetActivate(settingLevelListButton, inGameplay);

        SetActivate(settingCreditsButton, inMainMenu);
        SetActivate(settingPannel, true);

        if (inGameplay)
        {
            Time.timeScale = 0f;
        }
    }

    [ContextMenu("Close setting")]
    public void OnCloseSetting()
    {
        SetActivate(settingPannel, false);
        SetActivate(creditsPannel, false);
        Time.timeScale = 1f;
    }

    [ContextMenu("Credits")]
    public void OnCredits()
    {
        SetActivate(creditsPannel, true);
    }

    [ContextMenu("Retry")]
    public void OnRetry()
    {
        GameManager.Instance.RetryLevel();
    }

    [ContextMenu("Next")]
    public void OnNext()
    {
        GameManager.Instance.NextLevel();
    }

    [ContextMenu("Level list")]
    public void OnLevelList()
    {
        SceneLoad.Instance.LoadLevelList();
    }

    [ContextMenu("Home")]
    public void OnHome()
    {
        SceneLoad.Instance.LoadMenu();
    }

    [ContextMenu("Quit")]
    public void OnQuit()
    {
        SceneLoad.Instance.QuitGame();
    }

    private static void SetActivate(GameObject _gameObject, bool _active)
    {
        if (_gameObject != null)
        {
            _gameObject.SetActive(_active);
        }
    }
}