using UnEnemySystem.Interfaces.Movable;
using UnEnemySystem.Interfaces.StateMachine;
using UnEnemySystem.Unity.Extensions;
using UnEnemySystem.Unity.Movement;
using UnityEngine;

namespace UnEnemySystem.Unity.StateMachine
{
    public sealed class ChaseState : IState
    {
        private readonly EnemyBehaviour enemy;
        private readonly NavMeshEnemyMover mover;

        public ChaseState(EnemyBehaviour enemy, NavMeshEnemyMover mover)
        {
            this.enemy = enemy;
            this.mover = mover;
        }

        public void Enter()
        {
        }

        public void Tick()
        {
            Transform target = enemy.CurrentTarget;
            if (target == null || !enemy.IsTargetInsideDetectionRadius(target))
            {
                enemy.RememberLostTargetPosition();
                enemy.ChangeState(EnemyStateId.ReturnToLostPosition);
                return;
            }

            if (enemy.IsTargetInsideAttackDistance(target))
            {
                enemy.ChangeState(EnemyStateId.Attack);
                return;
            }

            mover.Move(new MoveContext(target.position.ToSystem(), enemy.Config.MovementSpeed));
        }

        public void Exit()
        {
        }
    }
}
