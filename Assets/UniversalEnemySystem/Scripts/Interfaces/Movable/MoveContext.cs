

namespace UnEnemySystem.Interfaces.Movable
{
    public struct MoveContext
    {
        public Vec3 Destination;
        public float Speed;

        public MoveContext(Vec3 destination, float speed)
        {
            Destination = destination;
            Speed = speed;
        }
    }
}