using System;
using UnityEngine;

namespace Game.Libraries
{
    [Serializable]
    public class AttackSettings
    {
        [SerializeField] private float meleeAttackDistance = 0.9f;
        [SerializeField] private float cooldownPerSpeedUnit = 0.2f;

        public float MeleeAttackDistance => meleeAttackDistance;
        public float CooldownPerSpeedUnit => cooldownPerSpeedUnit;
    }
}