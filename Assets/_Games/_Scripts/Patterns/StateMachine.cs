public class StateMachine
{
    private IState currentState;

    public IState CurrentState
    {
        get { return currentState; }
        private set { currentState = value; }
    }

    public void ChangeState(IState _state)
    {
        if (_state == null)
        {
            return;
        }

        currentState?.OnExitState();
        currentState = _state;
        currentState.OnEnterState();
    }

    public void UpdateState()
    {
        currentState?.OnUpdateState();
    }
}