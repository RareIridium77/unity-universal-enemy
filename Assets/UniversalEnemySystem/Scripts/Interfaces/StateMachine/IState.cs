

namespace UnEnemySystem.Interfaces.StateMachine
{
    public interface IState
    {
        /// <summary>
        /// On entering state
        /// </summary>
        void Enter();
        /// <summary>
        /// Tick of current state
        /// </summary>
        void Tick();
        /// <summary>
        /// On exiting state
        /// </summary>
        void Exit();
    }
}