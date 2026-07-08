#nullable enable

namespace UnEnemySystem.Interfaces.StateMachine
{
    public interface IStateMachine : ITickable
    {
        IState? CurrentState { get; }
        void ChangeState(IState state);
    }
}