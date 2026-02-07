using App.Models.DI;
using Game.Core.Models;
using Leopotam.EcsLite;

namespace Game.Features.Entity.Systems
{
    public class DestroySystem : IEcsInitSystem, IEcsRunSystem
    {
        [Inject] private readonly EntityAspect _entityAspect;
        [Inject] private readonly GameTime _gameTime;
        
        private EcsFilter _destroyFilter;
        
        public void Init(IEcsSystems systems)
        {
            var world = systems.GetWorld();

            _destroyFilter = world.Filter<EntityData.DestroyProcess>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _destroyFilter)
            {
                ref var destroyProcess = ref _entityAspect.DestroyProcess.Get(entity);
                if (destroyProcess.EndTime < _gameTime.Time) _entityAspect.DestroyUnitImmediate(entity);
            }
        }
    }
}