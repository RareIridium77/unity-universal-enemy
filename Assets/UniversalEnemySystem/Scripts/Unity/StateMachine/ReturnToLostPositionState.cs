using UnEnemySystem.Interfaces.Movable;
using UnEnemySystem.Interfaces.StateMachine;
using UnEnemySystem.Unity.Extensions;
using UnEnemySystem.Unity.Movement;

namespace UnEnemySystem.Unity.StateMachine
{
    public sealed class ReturnToLostPositionState : IState
    {
        private readonly EnemyBehaviour enemy;
        private readonly NavMeshEnemyMover mover;

        public ReturnToLostPositionState(EnemyBehaviour enemy, NavMeshEnemyMover mover)
        {
            this.enemy = enemy;
            this.mover = mover;
        }

        public void Enter()
        {
            mover.Move(new MoveContext(enemy.LastKnownTargetPosition.ToSystem(), enemy.Config.MovementSpeed));
            enemy.ClearCurrentTarget();
        }

        public void Tick()
        {
            if (enemy.TryFindTarget())
            {
                enemy.ChangeState(EnemyStateId.Chase);
                return;
            }

            if (mover.HasReachedDestination)
                enemy.ChangeState(EnemyStateId.Patrol);
        }

        public void Exit()
        {
        }
    }
}
