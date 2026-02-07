using App.Models.DI;
using Game.Core.Abstractions;
using Game.Features.Events;
using Game.Features.GameEvents.Models;
using Game.Features.GameEvents.Systems;
using Leopotam.EcsLite;

namespace Game.Features.GameEvents
{
    public class GameEventsAspect : IGameAspect
    {
        private readonly EcsEventHandler _ecsEventHandler = new();

        public readonly EventPool<GameEvent.OnBattleStart> OnBattleStart = new();
        public readonly EventPool<GameEvent.OnBattleEnd> OnBattleEnd = new();
        public readonly EventPool<GameEvent.OnUnitCreated> OnUnitCreated = new();
        public readonly EventPool<GameEvent.OnUnitStartedMove> OnUnitStartedMove = new();
        public readonly EventPool<GameEvent.OnUnitStoppedMove> OnUnitStoppedMove = new();
        public readonly EventPool<GameEvent.OnUnitAttack> OnUnitAttack = new();
        public readonly EventPool<GameEvent.OnUnitTakenDamage> OnUnitTakenDamage = new();
        public readonly EventPool<GameEvent.OnUnitDead> OnUnitDead = new();
        public readonly EventPool<GameEvent.OnUnitDestroy> OnUnitDestroy = new();

        public void PreInject(DependenciesContainer container)
        {
            _ecsEventHandler
                    
                .RegisterPool(OnBattleStart)
                .RegisterPool(OnBattleEnd)
                .RegisterPool(OnUnitCreated)
                .RegisterPool(OnUnitStartedMove)
                .RegisterPool(OnUnitStoppedMove)
                .RegisterPool(OnUnitAttack)
                .RegisterPool(OnUnitTakenDamage)
                .RegisterPool(OnUnitDead)
                .RegisterPool(OnUnitDestroy)
                
                ;
        }

        public void Init(EcsWorld world, EcsSystems systems, DependenciesContainer container)
        {
            systems.Add(new EventHandlerUpdateSystem(_ecsEventHandler));
        }
    }
}