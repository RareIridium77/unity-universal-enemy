

using UnEnemySystem.Interfaces.Damage;
using UnEnemySystem.Interfaces.Movable;

namespace UnEnemySystem.Interfaces
{
    public interface IEnemy : ITickable, IMovable, IDamageable
    {
    }
}