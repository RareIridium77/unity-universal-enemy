

using UnEnemySystem.Interfaces.Damage;
using UnEnemySystem.Interfaces.Movable;

namespace UnEnemySystem.Interfaces
{
    /// <summary>
    /// Constructed interface of Enemy. (ITickable, IMovable, IDamageable)
    /// </summary>
    public interface IEnemy : ITickable, IMovable, IDamageable
    {
    }
}