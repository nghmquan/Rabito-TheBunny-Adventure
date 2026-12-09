using UnityEngine;

public class UIEndGame : UIScreen
{
    [SerializeField] private EndgameHUD endgameHUD;

    public override bool MatchesState(GameState _state) => _state == GameState.END_GAME;

    public override void OnShow()
    {
        RefreshScore();
    }

    private void Awake()
    {
        ResolveHUD();
    }

    private void ResolveHUD()
    {
        if (endgameHUD == null)
        {
            endgameHUD = GetComponentInChildren<EndgameHUD>(true);
        }
    }

    public void RefreshScore()
    {
        ResolveHUD();
        if (endgameHUD != null)
        {
            endgameHUD.ShowScore();
        }
    }

    [ContextMenu("Retry")]
    public void Retry()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.END_GAME)
        {
            return;
        }

        RunButtonAction(() => GameManager.Instance.SelectLevel(0));
    }
}
