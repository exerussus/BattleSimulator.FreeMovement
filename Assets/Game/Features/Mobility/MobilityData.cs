using UnityEngine;

namespace Game.Features.Mobility
{
    public static class MobilityData
    {
        public struct Position
        {
            public Vector3 Value;
        }
        
        public struct MoveSpeed
        {
            public float Value;
        }
        
        public struct MoveDestination
        {
            public Vector3 Value;
        }
        
        public struct MoveTarget
        {
            public int Entity;
        }
        
        public struct DesiredVelocity
        {
            public Vector3 Value;
        }
        
        public struct MoveVelocity
        {
            public Vector3 Value;
        }
        
        public struct SpatialNode
        {
            public int Cell;
            public int Index;
        }
    }
}