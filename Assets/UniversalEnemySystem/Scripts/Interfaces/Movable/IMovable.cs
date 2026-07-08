

namespace UnEnemySystem.Interfaces.Movable
{
    public interface IMovable
    {
        void Move(MoveContext context);
        void Stop();
    }
}