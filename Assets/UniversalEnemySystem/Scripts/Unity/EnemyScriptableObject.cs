using UnityEngine;

namespace UnEnemySystem.Unity
{
    [CreateAssetMenu(fileName = "Enemy", menuName = "UnEnemy/Create Enemy")]
    public class EnemyScriptableObject : ScriptableObject
    {
        [Header("Movement")]
        [field: SerializeField, Min(1f)] public float MovementSpeed { get; } = 3.5f;

        [Header("Detection")]
        [field: SerializeField, Min(0f)] public float DetectionRadius { get; } = 8f;
        [field: SerializeField, Min(0f)] public float AttackDistance { get; } = 1.5f;

        [Header("Combat")]
        [field: SerializeField, Min(0f)] public float Damage { get; } = 10f;
        [field: SerializeField, Min(0.01f)] public float AttackRate { get; } = 1f;

        [Header("Health")]
        [field: SerializeField, Min(1f)] public float MaxHealth { get; } = 100f;
    }
}
