using App.Models.DI;
using Game.Features.Entity;
using Leopotam.EcsLite;

namespace Game.Features.Mobility.Systems
{
    public class PositionUpdateSystem : IEcsRunSystem
    {
        [Inject] public readonly MobilityAspect _mobilityAspect;
        [Inject] public readonly EntityAspect _entityAspect;
        
        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _mobilityAspect.AllAliveUnitPositionsFilter)
            {
                ref var unitData = ref _entityAspect.UnitObject.Get(entity);
                ref var positionData = ref _mobilityAspect.Position.Get(entity);
                
                if (unitData.Value.transform.position == positionData.Value) continue;

                positionData.Value = unitData.Value.transform.position;
                _mobilityAspect.SpatialCellsHandler.UpdateEntityCell(entity, positionData.Value);
            }
        }
    }
}