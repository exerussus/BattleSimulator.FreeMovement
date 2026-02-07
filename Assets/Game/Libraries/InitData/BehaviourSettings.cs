using System;
using UnityEngine;

namespace Game.Libraries
{
    [Serializable]
    public class BehaviourSettings
    {
        [SerializeField] private float aggressionRange = 10f;

        public float AggressionRange => aggressionRange;
    }
}