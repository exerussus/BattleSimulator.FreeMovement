using Game.Core.Abstractions;
using Game.Features.Animation;
using Game.Features.Behaviour;
using Game.Features.Debugging;
using Game.Features.Destructible;
using Game.Features.Entity;
using Game.Features.GameEvents;
using Game.Features.Match;
using Game.Features.Mobility;
using Game.Features.Ui;

namespace Game.Starter
{
    public static class FeaturesRegister
    {
        public static IGameAspect[] RegisterAll()
        {
            return new IGameAspect[]
            {
                new GameEventsAspect(),
                new EntityAspect(),
                new UiAspect(),
                new MobilityAspect(),
                new DestructibleAspect(),
                new BehaviorAspect(),
                new AnimationAspect(),
                new MatchAspect(),
                new DebugAspect(),
            };
        }
    }
}