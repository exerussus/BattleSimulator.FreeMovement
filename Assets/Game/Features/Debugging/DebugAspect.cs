using App.Models.DI;
using Game.Core.Abstractions;
using Leopotam.EcsLite;

namespace Game.Features.Debugging
{
    public class DebugAspect : IGameAspect
    {
        public void Init(EcsWorld world, EcsSystems systems, DependenciesContainer container)
        {
#if UNITY_EDITOR
            systems.Add(new Leopotam.EcsLite.UnityEditor.EcsWorldDebugSystem());
#endif
        }
    }
}