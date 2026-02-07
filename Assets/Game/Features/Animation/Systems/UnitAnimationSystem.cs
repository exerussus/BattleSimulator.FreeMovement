using App.Models.DI;
using Game.Features.Entity;
using Game.Features.Entity.Enums;
using Game.Features.GameEvents;
using Leopotam.EcsLite;

namespace Game.Features.Animation.Systems
{
    public class UnitAnimationSystem : IEcsRunSystem
    {
        [Inject] private readonly EntityAspect _entityAspect;
        [Inject] private readonly GameEventsAspect _eventsAspect;
        
        public void Run(IEcsSystems systems)
        {
            foreach (var data in _eventsAspect.OnUnitTakenDamage)
            {
                ref var unitObjectData = ref _entityAspect.UnitObject.Get(data.TargetEntity);
                unitObjectData.Value.InvokeAnimation(UnitAnimationType.Hurt);
            }
            foreach (var data in _eventsAspect.OnUnitDead)
            {
                ref var unitObjectData = ref _entityAspect.UnitObject.Get(data.DeadEntity);
                unitObjectData.Value.InvokeAnimation(UnitAnimationType.Death);
            }
        }
    }
}