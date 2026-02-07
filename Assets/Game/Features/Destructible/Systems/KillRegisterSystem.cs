using App.Models.DI;
using Game.Features.Entity;
using Game.Features.Events;
using Game.Features.GameEvents;
using Leopotam.EcsLite;

namespace Game.Features.Destructible.Systems
{
    public class KillRegisterSystem : IEcsRunSystem
    {
        [Inject] private readonly DestructibleAspect _destructibleAspect;
        [Inject] private readonly EntityAspect _entityAspect;
        [Inject] private readonly GameEventsAspect _eventsAspect;
        
        public void Run(IEcsSystems systems)
        {
            foreach (var data in _eventsAspect.OnUnitTakenDamage)
            {
                if (_entityAspect.DestroyProcess.Has(data.TargetEntity)) continue;
                
                ref var health = ref _destructibleAspect.Health.Get(data.TargetEntity);
                
                if (health.Current > 0) continue;
                
                _eventsAspect.OnUnitDead.Register(new GameEvent.OnUnitDead
                {
                    DeadEntity =  data.TargetEntity,
                    KillerEntity = data.OriginEntity
                });
                
                _entityAspect.DestroyUnit(data.TargetEntity);
            }
        }
    }
}