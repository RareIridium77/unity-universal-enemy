#nullable enable

namespace UnEnemySystem.Interfaces.Damage
{
    public struct DamageContext
    {
        public float DamageAmount;
        public IDamageCauser? DamageCauser;
        public Vec3 HitPoint;
        public Vec3 HitDirection;
        public DamageType DamageType;

        public DamageContext(float damageAmount, IDamageCauser? damageCauser, Vec3 hitPoint, Vec3 hitDirection, DamageType damageType)
        {
            DamageAmount = damageAmount;
            DamageCauser = damageCauser;
            HitPoint = hitPoint;
            HitDirection = hitDirection;
            DamageType = damageType;
        }
    }
}