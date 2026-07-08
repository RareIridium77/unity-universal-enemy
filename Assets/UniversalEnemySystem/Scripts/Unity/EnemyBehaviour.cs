using UnEnemySystem.Interfaces;
using UnEnemySystem.Interfaces.Damage;
using UnEnemySystem.Interfaces.Movable;
using UnEnemySystem.Unity.Combat;
using UnEnemySystem.Unity.Detection;
using UnEnemySystem.Unity.Extensions;
using UnEnemySystem.Unity.Health;
using UnEnemySystem.Unity.Movement;
using UnEnemySystem.Unity.StateMachine;
using UnityEngine;

#if UNITY_EDITOR
using static UnityEditor.Handles;
#endif

namespace UnEnemySystem.Unity
{
    [RequireComponent(typeof(NavMeshEnemyMover))]
    [RequireComponent(typeof(EnemyTargetDetector))]
    [RequireComponent(typeof(HealthComponent))]
    public class EnemyBehaviour : MonoBehaviour, IEnemy
    {
        [SerializeField] private EnemyScriptableObject config;
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private bool drawGizmos = true;

        private EnemyStateMachine stateMachine;
        private NavMeshEnemyMover mover;
        private EnemyTargetDetector detector;
        private HealthComponent health;
        private MeleeEnemyAttack attack;

        private PatrolState patrolState;
        private ChaseState chaseState;
        private AttackState attackState;
        private ReturnToLostPositionState returnToLostPositionState;

        public EnemyScriptableObject Config => config;
        public Transform CurrentTarget { get; private set; }
        public Vector3 LastKnownTargetPosition { get; private set; }
        public EnemyStateId CurrentState => stateMachine.CurrentStateId;

        private void Awake()
        {
            mover = GetComponent<NavMeshEnemyMover>();
            detector = GetComponent<EnemyTargetDetector>();
            health = GetComponent<HealthComponent>();

            health.Initialize(config.MaxHealth);
            attack = new MeleeEnemyAttack(transform, config.Damage, config.AttackRate);

            stateMachine = new EnemyStateMachine();
            patrolState = new PatrolState(this, mover, patrolPoints);
            chaseState = new ChaseState(this, mover);
            attackState = new AttackState(this, mover, attack);
            returnToLostPositionState = new ReturnToLostPositionState(this, mover);
        }

        private void Start()
        {
            ChangeState(EnemyStateId.Patrol);
        }

        private void Update()
        {
            Tick();
        }

        public void ChangeState(EnemyStateId stateId)
        {
            switch (stateId)
            {
                case EnemyStateId.Patrol:
                    stateMachine.ChangeState(stateId, patrolState);
                    break;
                case EnemyStateId.Chase:
                    stateMachine.ChangeState(stateId, chaseState);
                    break;
                case EnemyStateId.Attack:
                    stateMachine.ChangeState(stateId, attackState);
                    break;
                case EnemyStateId.ReturnToLostPosition:
                    stateMachine.ChangeState(stateId, returnToLostPositionState);
                    break;
            }
        }

        public bool TryFindTarget()
        {
            CurrentTarget = detector.Detect(config.DetectionRadius);
            return CurrentTarget != null;
        }

        public bool IsTargetInsideDetectionRadius(Transform target)
            => Vector3.Distance(transform.position, target.position) <= config.DetectionRadius;

        public bool IsTargetInsideAttackDistance(Transform target)
            => Vector3.Distance(transform.position, target.position) <= config.AttackDistance;

        public void RememberLostTargetPosition()
        {
            if (CurrentTarget != null)
                LastKnownTargetPosition = CurrentTarget.position;
        }

        public void ClearCurrentTarget()
        {
            CurrentTarget = null;
        }

        public void Move(MoveContext context)
        {
            mover.Move(context);
        }

        public void Stop()
        {
            mover.Stop();
        }

        public void TakeDamage(DamageContext context)
        {
            health.TakeDamage(context);
        }

        public void Tick()
        {
            stateMachine.Tick();
        }

        private void OnDrawGizmosSelected()
        {
            if (!drawGizmos || config == null)
                return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, config.DetectionRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, config.AttackDistance);

#if UNITY_EDITOR
            Label(transform.position + Vector3.up * 2f, Application.isPlaying ? CurrentState.ToString() : "Enemy");
#endif
        }
    }
}
