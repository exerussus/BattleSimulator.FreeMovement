using App.Models.DI;
using Game.Core.Models;
using Game.Features.Entity;
using Leopotam.EcsLite;

namespace Game.Features.Destructible.Systems
{
    public class AttackCooldownSystem : IEcsInitSystem, IEcsRunSystem
    {
        [Inject] private readonly DestructibleAspect _destructibleAspect;
        [Inject] private readonly GameTime _gameTime;

        private EcsFilter _cooldownFilter;
        
        public void Init(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            
            _cooldownFilter = world.Filter<DestructibleData.AttackCooldown>().Exc<EntityData.DestroyProcess>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _cooldownFilter)
            {
                ref var cooldownData = ref _destructibleAspect.AttackCooldown.Get(entity);
                if (cooldownData.EndTime < _gameTime.Time) _destructibleAspect.AttackCooldown.Del(entity);
            }
        }
    }
}