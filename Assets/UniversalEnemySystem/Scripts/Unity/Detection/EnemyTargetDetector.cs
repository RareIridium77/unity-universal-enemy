using UnityEngine;

namespace UnEnemySystem.Unity.Detection
{
    public sealed class EnemyTargetDetector : MonoBehaviour
    {
        [SerializeField] private LayerMask targetMask;
        [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;

        private readonly Collider[] results = new Collider[8];

        public Transform Detect(float radius)
        {
            int count = Physics.OverlapSphereNonAlloc(
                transform.position,
                radius,
                results,
                targetMask,
                triggerInteraction);

            Transform closest = null;
            float closestDistance = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                Collider candidate = results[i];
                if (candidate == null)
                    continue;

                float distance = (candidate.transform.position - transform.position).sqrMagnitude;
                if (distance >= closestDistance)
                    continue;

                closestDistance = distance;
                closest = candidate.transform;
            }

            return closest;
        }
    }
}
