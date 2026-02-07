using UnityEngine;

namespace Game.Features.Mobility.Models
{
    public readonly struct SeparationResult
    {
        public readonly Vector3 Force;
        public readonly float CrowdFactor;

        public SeparationResult(Vector3 force, float crowdFactor)
        {
            Force = force;
            CrowdFactor = crowdFactor;
        }
    }
}