using System.Collections.Generic;
using App.Models.DI;
using Game.Core.Models;
using Game.Features.Entity;
using Game.Features.Mobility.Models;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Features.Mobility.Systems
{
    public class VelocitySystem : IEcsInitSystem, IEcsRunSystem
    {
        [Inject] private readonly GameConfig _gameConfig;
        [Inject] private readonly MobilityAspect _mobilityAspect;
        [Inject] private readonly EntityAspect _entityAspect;

        private readonly List<SpatialCellsHandler.Hit> _hits = new(16);

        private EcsFilter _desiredMoveFilter;
        private EcsFilter _moveToPositionFilter;
        private EcsFilter _moveToTargetFilter;
        
        private float _separationRadius;
        private float _targetCloseSqrDistance;

        public void Init(IEcsSystems systems)
        {
            _separationRadius = _gameConfig.AttackSettings.MeleeAttackDistance * 0.7f;
            _targetCloseSqrDistance = _gameConfig.AttackSettings.MeleeAttackDistance * _gameConfig.AttackSettings.MeleeAttackDistance * 0.9f;
            var world = systems.GetWorld();
            
            _desiredMoveFilter = world.Filter<MobilityData.DesiredVelocity>().Exc<EntityData.DestroyProcess>().End();
            _moveToPositionFilter = world.Filter<MobilityData.DesiredVelocity>().Inc<MobilityData.MoveDestination>().Exc<EntityData.DestroyProcess>().End();
            _moveToTargetFilter = world.Filter<MobilityData.DesiredVelocity>().Inc<MobilityData.MoveTarget>().Exc<EntityData.DestroyProcess>().End();
        }
        
        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _moveToTargetFilter)
            {
                ref var velocityData = ref _mobilityAspect.DesiredVelocity.Get(entity);
                ref var positionData = ref _mobilityAspect.Position.Get(entity);
                ref var moveTargetData = ref _mobilityAspect.MoveTarget.Get(entity);
                ref var targetPositionData = ref _mobilityAspect.Position.Get(moveTargetData.Entity);
                
                if ((targetPositionData.Value - positionData.Value).sqrMagnitude < _targetCloseSqrDistance)
                {
                    velocityData.Value = new Vector3();
                    _mobilityAspect.MoveTarget.Del(entity);
                    continue;
                }
                velocityData.Value = (targetPositionData.Value - positionData.Value).normalized;
            }
            
            foreach (var entity in _moveToPositionFilter)
            {
                ref var velocityData = ref _mobilityAspect.DesiredVelocity.Get(entity);
                ref var positionData = ref _mobilityAspect.Position.Get(entity);
                ref var destinationData = ref _mobilityAspect.MoveDestination.Get(entity);

                if ((destinationData.Value - positionData.Value).sqrMagnitude < _targetCloseSqrDistance)
                {
                    velocityData.Value = new Vector3();
                    _mobilityAspect.MoveDestination.Del(entity);
                    continue;
                }
                velocityData.Value = (destinationData.Value - positionData.Value).normalized;
            }
            
            foreach (var entity in _desiredMoveFilter)
            {
                ref var positionData = ref _mobilityAspect.Position.Get(entity);
                ref var moveSpeedData = ref _mobilityAspect.MoveSpeed.Get(entity);
                ref var velocityData = ref _mobilityAspect.DesiredVelocity.Get(entity);
                var desiredVelocity = velocityData.Value * moveSpeedData.Value;
                ref var moveVelocityData = ref _mobilityAspect.MoveVelocity.Get(entity);
                var separationResult = CalculateSeparation(entity, positionData.Value, _separationRadius);
                var separationForce = Vector3.ClampMagnitude(separationResult.Force, moveSpeedData.Value * _gameConfig.MoveSettings.MaxSeparationSpeedFactor);
                var finalVelocity = desiredVelocity + separationForce;
                var slowdown = 1f - separationResult.CrowdFactor * _gameConfig.MoveSettings.CrowdSlowdownFactor;
                finalVelocity *= slowdown;
                moveVelocityData.Value = finalVelocity;
            }
        }
        
        private SeparationResult CalculateSeparation(int entity, Vector3 position, float searchRadius)
        {
            if (!_mobilityAspect.SpatialCellsHandler.GetEntities(position, searchRadius, _hits)) return new SeparationResult(Vector3.zero, 0f);

            var force = Vector3.zero;
            var totalWeight = 0f;

            for (var i = 0; i < _hits.Count; i++)
            {
                var other = _hits[i].Entity;
                if (other == entity) continue;

                ref var otherPos = ref _mobilityAspect.Position.Get(other);
                ref var otherUnit = ref _entityAspect.UnitObject.Get(other);

                var otherRadius = otherUnit.Value.View.transform.localScale.x * _separationRadius;

                var diff = position - otherPos.Value;
                var dist = diff.magnitude;
                if (dist < 0.0001f) continue;

                var combinedRadius = searchRadius + otherRadius;
                var penetration = combinedRadius - dist;

                if (penetration <= 0f) continue;

                var t = penetration / combinedRadius;
                var weight = t * t;

                force += (diff / dist) * weight;
                totalWeight += weight;
            }

            if (totalWeight <= 0f) return new SeparationResult(Vector3.zero, 0f);

            var avgForce = (force / totalWeight) * _gameConfig.MoveSettings.SeparationStrength;

            var crowdFactor = Mathf.Clamp01(totalWeight);

            return new SeparationResult(avgForce, crowdFactor);
        }
    }
}