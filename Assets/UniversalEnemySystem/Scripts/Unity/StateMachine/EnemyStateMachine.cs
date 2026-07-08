using UnEnemySystem.Interfaces.StateMachine;

namespace UnEnemySystem.Unity.StateMachine
{
    public sealed class EnemyStateMachine : IStateMachine
    {
        public IState CurrentState { get; private set; }
        public EnemyStateId CurrentStateId { get; private set; }

        public void ChangeState(EnemyStateId stateId, IState state)
        {
            CurrentState?.Exit();
            CurrentState = state;
            CurrentStateId = stateId;
            CurrentState.Enter();
        }

        public void ChangeState(IState state)
        {
            CurrentState?.Exit();
            CurrentState = state;
            CurrentState.Enter();
        }

        public void Tick()
        {
            CurrentState?.Tick();
        }
    }
}
