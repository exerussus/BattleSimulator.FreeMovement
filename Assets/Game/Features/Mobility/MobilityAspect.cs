using App.Models.DI;
using Game.Core.Abstractions;
using Game.Core.Extensions;
using Game.Core.Models;
using Game.Features.Entity;
using Game.Features.Mobility.Models;
using Game.Features.Mobility.Systems;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Features.Mobility
{
    public class MobilityAspect : IGameAspect
    {
        [Inject] public readonly GameTime GameTime;
        [Inject] public readonly GameConfig GameConfig;
        [Provide] public readonly SpatialCellsHandler SpatialCellsHandler = new();
        [Inject] public readonly EcsPool<MobilityData.Position> Position;
        [Inject] public readonly EcsPool<MobilityData.SpatialNode> SpatialNode;
        [Inject] public readonly EcsPool<MobilityData.MoveDestination> MoveDestination;
        [Inject] public readonly EcsPool<MobilityData.MoveTarget> MoveTarget;
        [Inject] public readonly EcsPool<MobilityData.MoveSpeed> MoveSpeed;
        [Inject] public readonly EcsPool<MobilityData.DesiredVelocity> DesiredVelocity;
        [Inject] public readonly EcsPool<MobilityData.MoveVelocity> MoveVelocity;

        public EcsFilter AllAliveUnitPositionsFilter { get; private set; }
        
        public void Init(EcsWorld world, EcsSystems systems, DependenciesContainer container)
        {
            SpatialCellsHandler.Initialize(GameConfig.MinWorldPosition, GameConfig.MaxWorldPosition, 3f, this);
            AllAliveUnitPositionsFilter = world.Filter<MobilityData.Position>().Inc<EntityData.UnitObject>().Exc<EntityData.DestroyProcess>().End();

            systems.Add(new MobilityUnitInitSystem());
            systems.Add(new PositionUpdateSystem());
            systems.Add(new VelocitySystem());
            systems.Add(new MoveSystem());
        }

        public void MoveEntityToPosition(int entity, Vector3 destination)
        {
            MoveTarget.Del(entity);

            ref var moveDestination = ref MoveDestination.AddOrGet(entity);
            moveDestination.Value = destination;
        }

        public void MoveEntityToOther(int entity, int targetEntity)
        {
            MoveDestination.Del(entity);

            ref var moveTarget = ref MoveTarget.AddOrGet(entity);
            moveTarget.Entity = targetEntity;
        }

        public void ForceStopMove(int entity)
        {
            MoveTarget.Del(entity);
            MoveDestination.Del(entity);
            ref var desiredVelocity = ref DesiredVelocity.Get(entity);
            desiredVelocity.Value = Vector3.zero;
        }

#if UNITY_EDITOR
        public void OnDrawGizmos()
        {
            SpatialCellsHandler.DrawGizmos(true, true);
        }
#endif
    }
}