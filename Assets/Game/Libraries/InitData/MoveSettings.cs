using System;
using UnityEngine;

namespace Game.Libraries
{
    [Serializable]
    public class MoveSettings
    {
        [SerializeField] private float separationStrength = 6f;
        [SerializeField] private float maxSeparationSpeedFactor = 0.6f;
        [SerializeField] private float crowdSlowdownFactor = 0.5f;
        [SerializeField] private float moveSpeedMultiply = 0.5f;

        public float SeparationStrength => separationStrength;
        public float MaxSeparationSpeedFactor => maxSeparationSpeedFactor;
        public float CrowdSlowdownFactor => crowdSlowdownFactor;
        public float MoveSpeedMultiply => moveSpeedMultiply;
    }
}