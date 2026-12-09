public class MainMenuState : GameStateBase
{
    public MainMenuState(GameManager _gameManager) : base(_gameManager, GameState.MAIN_MENU)
    {
    }

    public override void OnEnterState()
    {
        EnterMenuScreen();
    }
}
