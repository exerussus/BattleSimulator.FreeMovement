namespace Game.Features.Match.Models
{
    public class MatchState
    {
        public MatchState(Handle handle)
        {
            _handle = handle;
        }

        private readonly Handle _handle;

        public int AllUnitsCount => _handle.AllUnitsCount;
        public int PlayerUnitsCount => _handle.PlayerUnitsCount;
        public int EnemyUnitsCount => _handle.EnemyUnitsCount;
        public bool BattleStarted => _handle.BattleStarted;

        public class Handle
        {
            public int AllUnitsCount;
            public int PlayerUnitsCount;
            public int EnemyUnitsCount;
            public bool BattleStarted;
        }
    }
}