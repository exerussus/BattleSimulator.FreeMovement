namespace Game.Features.Destructible
{
    public static class DestructibleData
    {
        public struct AttackDamage
        {
            public float Value;
        }
        
        public struct AttackSpeed
        {
            public float Value;
        }
        
        public struct AttackRange
        {
            public float Value;
        }
        
        public struct AttackCooldown
        {
            public float EndTime;
        }
        
        public struct Health
        {
            public float Current;
            public float Max;
        }
    }
}