
using Game.Features.GameEvents.Models;
using Leopotam.EcsLite;

namespace Game.Features.GameEvents.Systems
{
    public class EventHandlerUpdateSystem : IEcsRunSystem
    {
        public EventHandlerUpdateSystem(EcsEventHandler ecsEventHandler)
        {
            _ecsEventHandler = ecsEventHandler;
        }

        private readonly EcsEventHandler _ecsEventHandler;
        
        public void Run(IEcsSystems systems)
        {
            _ecsEventHandler.Update();
        }
    }
}