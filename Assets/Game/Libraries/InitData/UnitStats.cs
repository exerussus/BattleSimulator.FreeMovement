using System;
using App.Extensions;
using UnityEngine;

namespace Game.Libraries
{
    [Serializable]
    public class UnitStats
    {
        public UnitStats() { }

        public UnitStats(float attack, float hp, float speed, float attackSpeed)
        {
            this.attack = attack;
            this.hp = hp;
            this.speed = speed;
            this.attackSpeed = attackSpeed;
        }

        [SerializeField] private float attack;
        [SerializeField] private float hp;
        [SerializeField] private float speed;
        [SerializeField] private float attackSpeed;
            
        public float Attack => attack;
        public float Hp => hp;
        public float Speed => speed;
        public float AttackSpeed => attackSpeed;
    }

    public static class UnitStatsExtensions
    {
        public static float GetHealth(this UnitStats stats, params UnitStats[] otherStats)
        {
            var hp = stats.Hp;

            if (otherStats.IsNullOrEmpty()) return hp;

            foreach (var unitStats in otherStats) hp += unitStats.Hp;

            return hp;
        }
        
        public static float GetAttackDamage(this UnitStats stats, params UnitStats[] otherStats)
        {
            var attack = stats.Attack;

            if (otherStats.IsNullOrEmpty()) return attack;

            foreach (var unitStats in otherStats) attack += unitStats.Attack;

            return attack;
        }
        
        public static float GetAttackSpeed(this UnitStats stats, params UnitStats[] otherStats)
        {
            var attackSpeed = stats.AttackSpeed;

            if (otherStats.IsNullOrEmpty()) return attackSpeed;

            foreach (var unitStats in otherStats) attackSpeed += unitStats.AttackSpeed;

            return attackSpeed;
        }
        
        public static float GetMoveSpeed(this UnitStats stats, params UnitStats[] otherStats)
        {
            var moveSpeed = stats.Speed;

            if (otherStats.IsNullOrEmpty()) return moveSpeed;

            foreach (var unitStats in otherStats) moveSpeed += unitStats.Speed;

            return moveSpeed;
        }
    }
}