using App.Models.DI;
using Leopotam.EcsLite;

namespace Game.Features.Match.Systems
{
    public class GameOverSystem : IEcsRunSystem
    {
        [Inject] private readonly MatchAspect _matchAspect;
        
        public void Run(IEcsSystems systems)
        {
            if (!_matchAspect.MatchState.BattleStarted) return;

            if (_matchAspect.MatchState.EnemyUnitsCount == 0)
            {
                _matchAspect.StopBattle(true);
            }
            else if (_matchAspect.MatchState.PlayerUnitsCount == 0)
            {
                _matchAspect.StopBattle(false);
            }
        }
    }
}