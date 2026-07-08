using UnEnemySystem.Interfaces.StateMachine;
using UnEnemySystem.Unity.Combat;
using UnEnemySystem.Unity.Movement;
using UnityEngine;

namespace UnEnemySystem.Unity.StateMachine
{
    public sealed class AttackState : IState
    {
        private readonly EnemyBehaviour enemy;
        private readonly NavMeshEnemyMover mover;
        private readonly MeleeEnemyAttack attack;

        public AttackState(EnemyBehaviour enemy, NavMeshEnemyMover mover, MeleeEnemyAttack attack)
        {
            this.enemy = enemy;
            this.mover = mover;
            this.attack = attack;
        }

        public void Enter()
        {
            mover.Stop();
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

            if (!enemy.IsTargetInsideAttackDistance(target))
            {
                enemy.ChangeState(EnemyStateId.Chase);
                return;
            }

            attack.TryAttack(target);
        }

        public void Exit()
        {
        }
    }
}
