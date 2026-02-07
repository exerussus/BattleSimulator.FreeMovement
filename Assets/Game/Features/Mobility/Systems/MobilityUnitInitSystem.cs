using App.Models.DI;
using Game.Core.Extensions;
using Game.Core.Models;
using Game.Features.Entity;
using Game.Libraries;
using Leopotam.EcsLite;

namespace Game.Features.Mobility.Systems
{
    public class MobilityUnitInitSystem : IEcsPreInitSystem
    {
        [Inject] private readonly GameConfig _gameConfig;
        [Inject] private readonly MobilityAspect _mobilityAspect;
        [Inject] private readonly EntityAspect _entityAspect;
        
        public void PreInit(IEcsSystems systems)
        {
            _entityAspect.OnUnitCreated += OnUnitCreated;
            _entityAspect.OnUnitCustomization += OnUnitCustomization;
            _entityAspect.OnUnitDestroy += OnUnitDestroy;
            _entityAspect.OnUnitDestroyImmediate += OnUnitDestroyImmediate;
        }

        private void OnUnitDestroy(int entity)
        {
            if (_mobilityAspect.SpatialNode.Has(entity))
            {
                _mobilityAspect.SpatialCellsHandler.RemoveEntity(entity);
                _mobilityAspect.SpatialNode.Del(entity);
            }
        }

        private void OnUnitDestroyImmediate(int entity)
        {
            if (_mobilityAspect.SpatialNode.Has(entity)) _mobilityAspect.SpatialCellsHandler.RemoveEntity(entity);
        }

        private void OnUnitCreated(int entity)
        {
            ref var unitView = ref _entityAspect.UnitObject.Get(entity);
            ref var positionData = ref _mobilityAspect.Position.Add(entity);
            positionData.Value = unitView.Value.transform.position;

            ref var node = ref _mobilityAspect.SpatialNode.Add(entity);
            node.Cell = -1;
            node.Index = -1;
            
            _mobilityAspect.SpatialCellsHandler.AddEntity(entity, positionData.Value);

            _mobilityAspect.DesiredVelocity.Add(entity);
            _mobilityAspect.MoveVelocity.Add(entity);
        }

        private void OnUnitCustomization(int entity)
        {
            ref var moveSpeedData = ref _mobilityAspect.MoveSpeed.AddOrGet(entity);
            ref var unitInfoData = ref _entityAspect.UnitInfo.Get(entity);
            moveSpeedData.Value =_gameConfig.BaseUnitStats.GetMoveSpeed(unitInfoData.Form.Modifier, unitInfoData.Color.Modifier, unitInfoData.Size.Modifier);
        }
    }
}