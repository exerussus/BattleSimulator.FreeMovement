using App.Models.DI;
using Game.Features.Entity;
using Game.Features.GameEvents;
using Game.Features.Match.Models;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Features.Match.Systems
{
    public class UnitsCountSystem : IEcsRunSystem
    {
        public UnitsCountSystem(MatchState.Handle matchStateHandle)
        {
            _handle = matchStateHandle;
        }

        [Inject] private readonly EntityAspect _entityAspect;
        [Inject] private readonly GameEventsAspect _eventsAspect;
        
        private MatchState.Handle _handle;

        public void Run(IEcsSystems systems)
        {
            foreach (var _ in _eventsAspect.OnUnitCreated)
            {
                RecalculateAmounts();
                return;
            }
            
            foreach (var _ in _eventsAspect.OnUnitDead)
            {
                RecalculateAmounts();
                return;
            }
            
        }

        private void RecalculateAmounts()
        {
            var playerUnits = 0;
            var enemyUnits = 0;
            
            foreach (var entity in _entityAspect.AllAliveUnitsFilter)
            {
                if (_entityAspect.PlayerMark.Has(entity)) playerUnits++;
                else enemyUnits++;
            }

            _handle.PlayerUnitsCount = playerUnits;
            _handle.EnemyUnitsCount = enemyUnits;
            _handle.AllUnitsCount = playerUnits + enemyUnits;
        }
    }
}