#nullable enable

namespace UnEnemySystem.Interfaces.Damage
{
    public struct DamageContext
    {
        /// <summary>
        /// Amount of damage
        /// </summary>
        public float DamageAmount;

        /// <summary>
        /// Unit that caused the damage
        /// </summary>
        public IDamageCauser? DamageCauser;
        /// <summary>
        /// Vector3 of hit point
        /// </summary>
        public Vec3 HitPoint;

        /// <summary>
        /// Vector3 of hit direction
        /// </summary>
        public Vec3 HitDirection;
        
        /// <summary>
        /// Type of damage
        /// </summary>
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