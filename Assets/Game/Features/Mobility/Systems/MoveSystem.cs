using App.Models.DI;
using Game.Core.Models;
using Game.Features.Entity;
using Leopotam.EcsLite;

namespace Game.Features.Mobility.Systems
{
    public class MoveSystem : IEcsInitSystem, IEcsRunSystem
    {
        [Inject] private readonly GameTime _gameTime;
        [Inject] private readonly GameConfig _gameConfig;
        [Inject] private readonly EntityAspect _entityAspect;
        [Inject] private readonly MobilityAspect _mobilityAspect;

        private EcsFilter _moveFilter;
        
        public void Init(IEcsSystems systems)
        {
            var world = systems.GetWorld();

            _moveFilter = world.Filter<MobilityData.MoveVelocity>().Exc<EntityData.DestroyProcess>().End();
        }
        
        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _moveFilter)
            {
                ref var moveVelocityData = ref _mobilityAspect.MoveVelocity.Get(entity);
                ref var unitViewData = ref _entityAspect.UnitObject.Get(entity);

                unitViewData.Value.transform.position += moveVelocityData.Value * _gameTime.DeltaTime * _gameConfig.MoveSettings.MoveSpeedMultiply;
            }
        }
    }
}