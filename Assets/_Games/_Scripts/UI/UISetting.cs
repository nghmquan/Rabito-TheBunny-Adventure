using UnityEngine;
using UnityEngine.UI;

public class UISetting : UIScreen
{
    [Header("Panel")]
    [SerializeField] private GameObject creditsPanel;

    [Header("Buttons")]
    [SerializeField] private GameObject retryButton;
    [SerializeField] private GameObject creditsButton;

    private void Awake()
    {
        ResolveButtons();
    }

    private void OnEnable()
    {
        RefreshButtons();
    }

    public override void OnHide()
    {
        UIManager.SetActivate(creditsPanel, false);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetScreensInteractable(true);
        }
    }

    private void ResolveButtons()
    {
        if (retryButton != null && creditsButton != null)
        {
            return;
        }

        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            if (retryButton == null && button.gameObject.name == "Retry")
            {
                retryButton = button.gameObject;
            }
            else if (creditsButton == null && button.gameObject.name == "Credits")
            {
                creditsButton = button.gameObject;
            }
        }
    }

    private void RefreshButtons()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        ResolveButtons();

        GameState currentState = GameManager.Instance.CurrentState;
        bool isMainMenu = currentState == GameState.MAIN_MENU;
        bool isGameplay = GameManager.Instance.IsGameplayState(currentState);

        UIManager.SetActivate(retryButton, isGameplay);
        UIManager.SetActivate(creditsButton, isMainMenu);
    }

    [ContextMenu("Open Setting")]
    public override void OpenSetting()
    {
        if (gameObject.activeSelf || GameManager.Instance == null || !GameManager.Instance.CanOpenSetting())
        {
            return;
        }

        GameState currentState = GameManager.Instance.CurrentState;
        bool isMainMenu = currentState == GameState.MAIN_MENU;
        bool isGameplay = GameManager.Instance.IsGameplayState(currentState);

        if (!isMainMenu && !isGameplay)
        {
            return;
        }

        RunButtonAction(() =>
        {
            if (gameObject.activeSelf)
            {
                return;
            }

            RefreshButtons();
            UIManager.SetActivate(gameObject, true);

            if (UIManager.Instance != null)
            {
                UIManager.Instance.SetScreensInteractable(false, this);
            }

            if (isGameplay)
            {
                GameManager.Instance.PauseGame();
            }
        });
    }

    [ContextMenu("Close")]
    public void Close()
    {
        RunButtonAction(() =>
        {
            CloseAllPanels();

            if (GameManager.Instance != null && GameManager.Instance.IsGameplayState())
            {
                GameManager.Instance.ResumeGame();
            }
        });
    }

    [ContextMenu("Credits")]
    public void OpenCredits()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.MAIN_MENU)
        {
            return;
        }

        RunButtonAction(() => UIManager.SetActivate(creditsPanel, true));
    }

    [ContextMenu("Close Credits")]
    public void CloseCredits()
    {
        RunButtonAction(() => UIManager.SetActivate(creditsPanel, false));
    }

    [ContextMenu("Retry")]
    public void Retry()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameplayState())
        {
            return;
        }

        RunButtonAction(() =>
        {
            CloseAllPanels();
            GameManager.Instance.RetryLevel();
        });
    }

    public void CloseAllPanels()
    {
        UIManager.SetActivate(gameObject, false);
        UIManager.SetActivate(creditsPanel, false);

        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetScreensInteractable(true);
        }
    }
}
