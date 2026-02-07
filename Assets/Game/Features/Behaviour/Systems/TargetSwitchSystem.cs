using App.Models.DI;
using Game.Features.Destructible;
using Game.Features.Entity;
using Game.Features.GameEvents;
using Leopotam.EcsLite;

namespace Game.Features.Behaviour.Systems
{
    public class TargetSwitchSystem : IEcsRunSystem
    {
        [Inject] private BehaviorAspect _behaviorAspect;
        [Inject] private EntityAspect _entityAspect;
        [Inject] private GameEventsAspect _eventAspect;
        [Inject] private DestructibleAspect _destructibleAspect;
        
        public void Run(IEcsSystems systems)
        {
            foreach (var data in _eventAspect.OnUnitTakenDamage)
            {
                if (_entityAspect.DestroyProcess.Has(data.TargetEntity)) continue;
                
                ref var health = ref _destructibleAspect.Health.Get(data.TargetEntity);
                if (health.Current <= 0) continue;

                if (_behaviorAspect.AttackProcess.Has(data.TargetEntity))
                {
                    ref var attackProcess = ref _behaviorAspect.AttackProcess.Get(data.TargetEntity);
                    if (attackProcess.NeedMove)
                    {
                        attackProcess.TargetEntity = data.OriginEntity;
                        attackProcess.NeedMove = false;
                    }
                }
                else if (_behaviorAspect.LookingTargetProcess.Has(data.TargetEntity))
                {
                    _behaviorAspect.LookingTargetProcess.Del(data.TargetEntity);
                    
                    ref var attackProcess = ref _behaviorAspect.AttackProcess.Add(data.TargetEntity);
                    attackProcess.TargetEntity = data.OriginEntity;
                }
                else
                {
                    ref var attackProcess = ref _behaviorAspect.AttackProcess.Add(data.TargetEntity);
                    attackProcess.TargetEntity = data.OriginEntity;
                }
            }
        }
    }
}