using System;
using UnEnemySystem.Interfaces.Damage;
using UnityEngine;

namespace UnEnemySystem.Unity.Health
{
    public sealed class HealthComponent : MonoBehaviour, IDamageable
    {
        public event Action Died;

        [SerializeField, Min(1f)] private float maxHealth = 100f;

        public float CurrentHealth { get; private set; }

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void Initialize(float health)
        {
            maxHealth = health;
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(DamageContext context)
        {
            if (CurrentHealth <= 0f)
                return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - context.DamageAmount);

            if (CurrentHealth <= 0f)
                Died?.Invoke();
        }
    }
}
