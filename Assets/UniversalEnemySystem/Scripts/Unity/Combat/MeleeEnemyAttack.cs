using UnEnemySystem.Interfaces.Damage;
using UnEnemySystem.Unity.Extensions;
using UnityEngine;

namespace UnEnemySystem.Unity.Combat
{
    public sealed class MeleeEnemyAttack
    {
        private readonly Transform owner;
        private readonly float damage;
        private readonly float attackRate;

        private float nextAttackTime;

        public MeleeEnemyAttack(Transform owner, float damage, float attackRate)
        {
            this.owner = owner;
            this.damage = damage;
            this.attackRate = attackRate;
        }

        public void TryAttack(Transform target)
        {
            if (Time.time < nextAttackTime)
                return;

            if (target.TryGetComponent(out IDamageable damageable))
            {
                Vector3 direction = (target.position - owner.position).normalized;
                var context = new DamageContext(
                    damage,
                    null,
                    target.position.ToSystem(),
                    direction.ToSystem(),
                    DamageType.Physical);

                damageable.TakeDamage(context);
            }

            nextAttackTime = Time.time + 1f / attackRate;
        }
    }
}
