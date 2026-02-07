using App.Models.DI;
using Game.Core.Abstractions;
using Game.Features.Animation.Systems;
using Leopotam.EcsLite;

namespace Game.Features.Animation
{
    public class AnimationAspect : IGameAspect
    {
        public void Init(EcsWorld world, EcsSystems systems, DependenciesContainer container)
        {
            systems.Add(new UnitAnimationSystem());
        }
    }
}