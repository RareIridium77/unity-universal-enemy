using UnityEngine;

namespace UnEnemySystem.Unity
{
    [CreateAssetMenu(fileName = "Enemy", menuName = "UnEnemy/Create Enemy")]
    public class EnemyScriptableObject : ScriptableObject
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float movementSpeed = 3.5f;

        [Header("Detection")]
        [SerializeField, Min(0f)] private float detectionRadius = 8f;
        [SerializeField, Min(0f)] private float attackDistance = 1.5f;

        [Header("Combat")]
        [SerializeField, Min(0f)] private float damage = 10f;
        [SerializeField, Min(0.01f)] private float attackRate = 1f;

        [Header("Health")]
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        public float MovementSpeed => movementSpeed;
        public float DetectionRadius => detectionRadius;
        public float AttackDistance => attackDistance;
        public float Damage => damage;
        public float AttackRate => attackRate;
        public float MaxHealth => maxHealth;
    }
}
