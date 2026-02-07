
using Game.Features.GameEvents.Models;

namespace Game.Features.Events
{
    public static class GameEvent
    {
        public struct OnBattleStart : IGameEvent
        {
            
        }
        
        public struct OnBattleEnd : IGameEvent
        {
            public bool IsPlayerWon;
        }
        
        public struct OnUnitCreated : IGameEvent
        {
            public int UnitEntity;
        }
        
        public struct OnUnitStartedMove : IGameEvent
        {
            public int UnitEntity;
        }
        
        public struct OnUnitStoppedMove : IGameEvent
        {
            public int UnitEntity;
        }
        
        public struct OnUnitAttack : IGameEvent
        {
            public int OriginEntity;
            public int TargetEntity;
        }
        
        public struct OnUnitTakenDamage : IGameEvent
        {
            public int OriginEntity;
            public int TargetEntity;
            public float Damage;
        }
        
        public struct OnUnitDead : IGameEvent
        {
            public int DeadEntity;
            public int KillerEntity;
        }
        
        public struct OnUnitDestroy : IGameEvent
        {
            public int UnitEntity;
        }
    }
}