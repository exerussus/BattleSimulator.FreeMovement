namespace Game.Features.Match.Models
{
    public class MatchStatistics
    {
        public MatchStatistics(Handle handle)
        {
            _handle = handle;
        }

        private readonly Handle _handle;
        
        public float PlayerUnitTotalDamage => _handle.PlayerUnitTotalDamage;
        public float EnemyUnitTotalDamage => _handle.EnemyUnitTotalDamage;
        public int StartedPlayerUnits => _handle.StartedPlayerUnits;
        public int StartedEnemyUnits => _handle.StartedEnemyUnits;
        
        public class Handle
        {
            public float PlayerUnitTotalDamage;
            public float EnemyUnitTotalDamage;
            public int StartedPlayerUnits;
            public int StartedEnemyUnits;
        }
    }
}