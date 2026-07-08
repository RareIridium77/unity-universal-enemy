

using UnEnemySystem.Interfaces;
using UnityEngine;

namespace UnEnemySystem.Unity.Extensions
{
    public static class Vec3Extensions
    {
        public static Vector3 ToUnity(this Vec3 vec)
            => new Vector3(vec.X, vec.Y, vec.Z);
        
        public static Vec3 ToSystem(this Vector3 vec)
            => new Vec3(vec.x, vec.y, vec.z);
    }
}