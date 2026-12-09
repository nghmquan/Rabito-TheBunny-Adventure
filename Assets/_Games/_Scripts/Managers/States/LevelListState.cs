public class LevelListState : GameStateBase
{
    public LevelListState(GameManager _gameManager) : base(_gameManager, GameState.LEVEL_LIST)
    {
    }

    public override void OnEnterState()
    {
        EnterMenuScreen();
    }
}
