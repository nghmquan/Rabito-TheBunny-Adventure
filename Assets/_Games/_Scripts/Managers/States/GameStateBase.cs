public abstract class GameStateBase : IState
{
    protected readonly GameManager gameManager;

    private GameState stateType;

    public GameState StateType 
    {
        get {return stateType; } 
    }

    protected GameStateBase(GameManager _gameManager, GameState _stateType)
    {
        gameManager = _gameManager;
        stateType = _stateType;
    }

    public virtual void OnEnterState() { }

    public virtual void OnUpdateState() { }

    public virtual void OnExitState() { }

    protected void EnterMenuScreen()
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

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowStateUI(StateType);
        }
    }
}
