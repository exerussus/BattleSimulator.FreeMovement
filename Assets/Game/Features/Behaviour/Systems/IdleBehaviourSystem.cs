using App.Models.DI;
using Game.Features.Entity;
using Game.Features.Match;
using Game.Features.Mobility;
using Leopotam.EcsLite;

namespace Game.Features.Behaviour.Systems
{
    public class IdleBehaviourSystem : IEcsInitSystem, IEcsRunSystem
    {
        [Inject] private readonly BehaviorAspect _behaviorAspect;
        [Inject] private readonly MatchAspect _matchAspect;

        private EcsFilter _idleFilter;
        
        public void Init(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            
            _idleFilter = world.Filter<MobilityData.Position>().Exc<BehaviourData.LookingTargetProcess>().Exc<BehaviourData.AttackProcess>().Exc<EntityData.DestroyProcess>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if (!_matchAspect.MatchState.BattleStarted) return;
            
            foreach (var entity in _idleFilter)
            {
                _behaviorAspect.LookingTargetProcess.Add(entity);
                return; // return тут намеренно, чтобы размазать нагрузку по кадрам от поиска целей
            }
        }
    }
}