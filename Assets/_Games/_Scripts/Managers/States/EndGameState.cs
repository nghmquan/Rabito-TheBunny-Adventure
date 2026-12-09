public class EndGameState : GameStateBase
{
    public EndGameState(GameManager _gameManager) : base(_gameManager, GameState.END_GAME)
    {
    }

    public override void OnEnterState()
    {
        EnterMenuScreen();
    }
}
