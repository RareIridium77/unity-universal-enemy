using UnEnemySystem.Interfaces.Movable;
using UnEnemySystem.Unity.Extensions;
using UnityEngine;
using UnityEngine.AI;

namespace UnEnemySystem.Unity.Movement
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class NavMeshEnemyMover : MonoBehaviour, IMovable
    {
        private NavMeshAgent agent;

        public bool HasReachedDestination =>
            !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        public void Move(MoveContext context)
        {
            agent.speed = context.Speed;
            agent.isStopped = false;
            agent.SetDestination(context.Destination.ToVector3());
        }

        public void Stop()
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }
}
