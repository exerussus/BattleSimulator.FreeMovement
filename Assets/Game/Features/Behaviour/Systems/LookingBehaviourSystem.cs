using System.Collections.Generic;
using App.Models.DI;
using Game.Core.Models;
using Game.Features.Entity;
using Game.Features.Match;
using Game.Features.Mobility;
using Game.Features.Mobility.Models;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Features.Behaviour.Systems
{
    public class LookingBehaviourSystem : IEcsInitSystem, IEcsRunSystem
    {
        [Inject] private readonly GameTime _gameTime;
        [Inject] private readonly GameConfig _gameConfig;
        [Inject] private readonly MobilityAspect _mobilityAspect;
        [Inject] private readonly EntityAspect _entityAspect;
        [Inject] private readonly BehaviorAspect _behaviorAspect;
        [Inject] private readonly MatchAspect _matchAspect;
        
        private readonly List<SpatialCellsHandler.Hit> _hits = new(8);

        private EcsFilter _playerUnitFilter;
        private EcsFilter _enemyUnitFilter;
        private EcsFilter _lookingTargetFilter;

        private const float CheckTargetDelay = 0.4f;
        
        public void Init(IEcsSystems systems)
        {
            var world = systems.GetWorld();

            _playerUnitFilter = world.Filter<EntityData.UnitObject>().Inc<EntityData.PlayerMark>().Exc<EntityData.DestroyProcess>().End();
            _enemyUnitFilter = world.Filter<EntityData.UnitObject>().Exc<EntityData.PlayerMark>().Exc<EntityData.DestroyProcess>().End();
            _lookingTargetFilter = world.Filter<BehaviourData.LookingTargetProcess>().Exc<EntityData.DestroyProcess>().End();
        }
        
        public void Run(IEcsSystems systems)
        {
            if (!_matchAspect.MatchState.BattleStarted) return;
            if (_matchAspect.MatchState.EnemyUnitsCount == 0 || _matchAspect.MatchState.PlayerUnitsCount == 0) return;

            foreach (var entity in _lookingTargetFilter)
            {
                ref var lookingTargetData = ref _behaviorAspect.LookingTargetProcess.Get(entity);
                
                if (lookingTargetData.NextCheckTime > _gameTime.Time) continue;
                
                lookingTargetData.NextCheckTime = _gameTime.Time + CheckTargetDelay;

                if (_matchAspect.MatchState.AllUnitsCount > 10)
                {
                    LookingWithSpatialCells(entity);
                }
                else
                {
                    LookingWithFilter(entity);
                }
            }
        }

        /// <summary> Тут напрямую ищем противников, чтобы упростить затраты + форсировать нахождение цели. Это поможет игру не растягивать. </summary>
        private void LookingWithFilter(int entity)
        {
            var filter = _entityAspect.PlayerMark.Has(entity) ? _enemyUnitFilter : _playerUnitFilter;

            ref var positionData = ref _mobilityAspect.Position.Get(entity);
            var bestTarget = -1;
            var bestSqrDistance = float.MaxValue;
            
            foreach (var enemyEntity in filter)
            {
                ref var enemyPositionData = ref _mobilityAspect.Position.Get(enemyEntity);
                
                var sqrDistance = (enemyPositionData.Value - positionData.Value).sqrMagnitude;
                if (sqrDistance < bestSqrDistance)
                {
                    bestSqrDistance = sqrDistance;
                    bestTarget = enemyEntity;
                }
            }
            
            if (bestTarget == -1) return;
            
            ref var attackProcess = ref _behaviorAspect.AttackProcess.Add(entity);
            attackProcess.TargetEntity = bestTarget;
            _behaviorAspect.LookingTargetProcess.Del(entity);
        }
        
        /// <summary> Тут ищем противников по клеткам, если много юнитов на карте. </summary>
        private void LookingWithSpatialCells(int entity)
        {
            ref var positionData = ref _mobilityAspect.Position.Get(entity);
            var isPlayerUnit = _entityAspect.PlayerMark.Has(entity);
            var foundTarget = false;
                
            if (_mobilityAspect.SpatialCellsHandler.GetEntities(positionData.Value, _gameConfig.BehaviourSettings.AggressionRange, _hits))
            {
                foreach (var hit in _hits)
                {
                    if (isPlayerUnit != _entityAspect.PlayerMark.Has(hit.Entity))
                    {
                        ref var attackProcess = ref _behaviorAspect.AttackProcess.Add(entity);
                        attackProcess.TargetEntity = hit.Entity;
                        _behaviorAspect.LookingTargetProcess.Del(entity);
                        foundTarget = true;
                        break;
                    }
                }
            }
                
            if (foundTarget) return;

            var lookingPosition = _gameConfig.CenterWorldPosition + GetRandomBehaviourRange();
            _mobilityAspect.MoveEntityToPosition(entity, new Vector3(lookingPosition.x, 0, lookingPosition.y));
        }

        private Vector2 GetRandomBehaviourRange()
        {
            var range = _gameConfig.BehaviourSettings.AggressionRange;
            return new Vector2(Random.Range(-range, range), Random.Range(-range, range));
        }
    }
}