using UnityEngine;

public class UIMainMenu : UIScreen
{
    public override bool MatchesState(GameState _state) => _state == GameState.MAIN_MENU;

    [ContextMenu("Start Game")]
    public void StartGame()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.MAIN_MENU)
        {
            return;
        }

        RunButtonAction(() => GameManager.Instance.GoToLevelList());
    }

    [ContextMenu("Setting")]
    public void Setting()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.MAIN_MENU)
        {
            return;
        }

        OpenSetting();
    }

    [ContextMenu("Quit")]
    public void Quit()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.MAIN_MENU)
        {
            return;
        }

        RunButtonAction(() => GameManager.Instance.QuitGame());
    }
}
