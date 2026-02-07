using App.Models.DI;
using Game.Core.Abstractions;
using Game.Features.Behaviour.Systems;
using Leopotam.EcsLite;

namespace Game.Features.Behaviour
{
    public class BehaviorAspect : IGameAspect
    {
        [Inject] public readonly EcsPool<BehaviourData.AttackProcess> AttackProcess;
        [Inject] public readonly EcsPool<BehaviourData.LookingTargetProcess> LookingTargetProcess;
        
        public void Init(EcsWorld world, EcsSystems systems, DependenciesContainer container)
        {
            systems.Add(new TargetSwitchSystem());
            systems.Add(new AttackBehaviourSystem());
            systems.Add(new LookingBehaviourSystem());
            systems.Add(new IdleBehaviourSystem());
        }
    }
}