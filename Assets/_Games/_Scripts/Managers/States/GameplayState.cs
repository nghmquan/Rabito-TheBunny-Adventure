public class GameplayState : GameStateBase
{
    public GameplayState(GameManager _gameManager, GameState _stateType) : base(_gameManager, _stateType)
    {
    }

    public override void OnEnterState()
    {
        gameManager.ResumeGame();

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowStateUI(StateType);
        }

        gameManager.BeginLevel(Coin.ActiveCoins.Count);

        if (PlayerControl.Instance != null)
        {
            PlayerControl.Instance.InitializeLevelPlayer();
        }
    }

    public override void OnExitState()
    {
        gameManager.ResumeGame();

        if (PlayerControl.Instance != null)
        {
            PlayerControl.Instance.CleanupLevelPlayer();
        }

        if (CameraManager.Instance != null)
        {
            CameraManager.Instance.ClearTarget();
        }
    }
}
