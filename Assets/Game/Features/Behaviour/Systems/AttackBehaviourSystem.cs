using App.Models.DI;
using Game.Core.Models;
using Game.Features.Destructible;
using Game.Features.Entity;
using Game.Features.Match;
using Game.Features.Mobility;
using Leopotam.EcsLite;

namespace Game.Features.Behaviour.Systems
{
    public class AttackBehaviourSystem : IEcsInitSystem, IEcsRunSystem
    {
        [Inject] private readonly GameTime _gameTime;
        [Inject] private readonly GameConfig _gameConfig;
        [Inject] private readonly MobilityAspect _mobilityAspect;
        [Inject] private readonly EntityAspect _entityAspect;
        [Inject] private readonly BehaviorAspect _behaviorAspect;
        [Inject] private readonly DestructibleAspect _destructibleAspect;
        [Inject] private readonly MatchAspect _matchAspect;

        private EcsFilter _attackTargetFilter;
        
        public void Init(IEcsSystems systems)
        {
            var world = systems.GetWorld();

            _attackTargetFilter = world.Filter<BehaviourData.AttackProcess>().Exc<EntityData.DestroyProcess>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_matchAspect.MatchState.BattleStarted) return;
            
            foreach (var entity in _attackTargetFilter)
            {
                ref var attackProcess = ref _behaviorAspect.AttackProcess.Get(entity);
                
                if (_entityAspect.DestroyProcess.Has(attackProcess.TargetEntity))
                {
                    _behaviorAspect.AttackProcess.Del(entity);
                    _mobilityAspect.ForceStopMove(entity);
                    continue;
                }
                
                if (_destructibleAspect.AttackCooldown.Has(entity)) continue;

                ref var originPositionData = ref _mobilityAspect.Position.Get(entity);
                ref var originAttackRangeData = ref _destructibleAspect.AttackRange.Get(entity);
                ref var targetPositionData = ref _mobilityAspect.Position.Get(attackProcess.TargetEntity);
                
                var sqrDistance = (targetPositionData.Value - originPositionData.Value).sqrMagnitude;

                if (sqrDistance > originAttackRangeData.Value * originAttackRangeData.Value)
                {
                    attackProcess.NeedMove = true;
                    if (!_mobilityAspect.MoveTarget.Has(entity))
                    {
                        _mobilityAspect.MoveEntityToOther(entity, attackProcess.TargetEntity);
                    }
                }
                else
                {
                    attackProcess.NeedMove = false;
                    if (_mobilityAspect.MoveTarget.Has(entity))
                    {
                        _mobilityAspect.ForceStopMove(entity);
                    }
                    
                    _destructibleAspect.AttackUnit(entity, attackProcess.TargetEntity);
                }
            }
        }
    }
}