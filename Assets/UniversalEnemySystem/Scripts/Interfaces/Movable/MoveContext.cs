

namespace UnEnemySystem.Interfaces.Movable
{
    public struct MoveContext
    {
        /// <summary>
        /// Destination for NPC to move
        /// </summary>
        public Vec3 Destination;

        /// <summary>
        /// Speed of the movement
        /// </summary>
        public float Speed;

        public MoveContext(Vec3 destination, float speed)
        {
            Destination = destination;
            Speed = speed;
        }
    }
}