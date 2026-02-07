using App.Models.DI;
using Game.Features.Entity;
using Game.Features.GameEvents;
using Game.Features.Match.Models;
using Leopotam.EcsLite;

namespace Game.Features.Match.Systems
{
    public class StatisticsSystem : IEcsRunSystem
    {
        public StatisticsSystem(MatchStatistics.Handle handle)
        {
            _handle = handle;
        }
        
        [Inject] private readonly MatchAspect _matchAspect;
        [Inject] private readonly EntityAspect _entityAspect;
        [Inject] private readonly GameEventsAspect _gameEventsAspect;

        private readonly MatchStatistics.Handle _handle;
        
        public void Run(IEcsSystems systems)
        {
            foreach (var _ in _gameEventsAspect.OnBattleStart)
            {
                _handle.StartedPlayerUnits = _matchAspect.MatchState.PlayerUnitsCount;
                _handle.StartedEnemyUnits = _matchAspect.MatchState.EnemyUnitsCount;
            }
            
            foreach (var data in _gameEventsAspect.OnUnitTakenDamage)
            {
                if (_entityAspect.PlayerMark.Has(data.OriginEntity))
                {
                    _handle.PlayerUnitTotalDamage += data.Damage;
                }
                else
                {
                    _handle.EnemyUnitTotalDamage += data.Damage;
                }
            }
        }
    }
}