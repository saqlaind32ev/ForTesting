
namespace StateMachine
{
    public interface IAppState
    {
        void ChangeState(AppState currentState, AppState nextState);
        void ResumePrevState(AppState currentState);
    }
}