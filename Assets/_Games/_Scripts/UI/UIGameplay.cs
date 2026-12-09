using UnityEngine;

public class UIGameplay : UIScreen
{
    [Header("Gameplay HUD")]
    [SerializeField] private GameplayHUD gameplayHUD;

    public override bool MatchesState(GameState _state)
    {
        return GameManager.Instance != null && GameManager.Instance.IsGameplayState(_state);
    }

    private void Awake()
    {
        DisableNonButtonRaycastTargets();
        ResolveHUD();
    }

    private void ResolveHUD()
    {
        if (gameplayHUD == null)
        {
            gameplayHUD = GetComponentInChildren<GameplayHUD>(true);
        }
    }

    public void SetupHUD(int _lives, int _totalCoins)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameplayState())
        {
            return;
        }

        ResolveHUD();
        if (gameplayHUD != null)
        {
            gameplayHUD.SetUp(_lives, _totalCoins);
        }
    }

    public void UpdateLives(int _lives)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameplayState())
        {
            return;
        }

        ResolveHUD();
        if (gameplayHUD != null)
        {
            gameplayHUD.SetLives(_lives);
        }
    }

    public void UpdateCoins(int _collected)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameplayState())
        {
            return;
        }

        ResolveHUD();
        if (gameplayHUD != null)
        {
            gameplayHUD.SetCollected(_collected);
        }
    }

    public void UpdateScore(int _score)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameplayState())
        {
            return;
        }

        ResolveHUD();
        if (gameplayHUD != null)
        {
            gameplayHUD.SetScore(_score);
        }
    }

    [ContextMenu("Next Level")]
    public void NextLevel()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameplayState())
        {
            return;
        }

        RunButtonAction(() => GameManager.Instance.NextLevel());
    }
}
