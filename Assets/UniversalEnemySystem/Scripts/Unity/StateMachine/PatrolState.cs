using UnEnemySystem.Interfaces.Movable;
using UnEnemySystem.Interfaces.StateMachine;
using UnEnemySystem.Unity.Extensions;
using UnEnemySystem.Unity.Movement;
using UnityEngine;

namespace UnEnemySystem.Unity.StateMachine
{
    public sealed class PatrolState : IState
    {
        private readonly EnemyBehaviour enemy;
        private readonly NavMeshEnemyMover mover;
        private readonly Transform[] patrolPoints;

        private int currentPointIndex;

        public PatrolState(EnemyBehaviour enemy, NavMeshEnemyMover mover, Transform[] patrolPoints)
        {
            this.enemy = enemy;
            this.mover = mover;
            this.patrolPoints = patrolPoints;
        }

        public void Enter()
        {
            MoveToCurrentPoint();
        }

        public void Tick()
        {
            if (enemy.TryFindTarget())
            {
                enemy.ChangeState(EnemyStateId.Chase);
                return;
            }

            if (patrolPoints.Length == 0 || !mover.HasReachedDestination)
                return;

            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
            MoveToCurrentPoint();
        }

        public void Exit()
        {
        }

        private void MoveToCurrentPoint()
        {
            if (patrolPoints.Length == 0)
            {
                mover.Stop();
                return;
            }

            mover.Move(new MoveContext(
                patrolPoints[currentPointIndex].position.ToSystem(),
                enemy.Config.MovementSpeed));
        }
    }
}
