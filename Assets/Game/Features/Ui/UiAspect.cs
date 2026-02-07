using App.Models.DI;
using Game.Core.Abstractions;
using Game.Features.Entity;
using Game.Features.Match;
using Game.Features.Ui.MonoBehaviours;
using Leopotam.EcsLite;

namespace Game.Features.Ui
{
    public class UiAspect : IGameAspect
    {
        [Inject] private readonly EntityAspect _entityAspect;
        [Inject] private readonly MatchAspect _matchAspect;
        [Inject] private readonly GameUiPanel _gameUiPanel;

        public void Init(EcsWorld world, EcsSystems systems, DependenciesContainer container)
        {
            _gameUiPanel.OnInputStart += Start;
            _gameUiPanel.OnInputReroll += Reroll;
        }

        private void Start()
        {
            _gameUiPanel.SetButtonsActive(false);
            _matchAspect.StartBattle();
        }

        private void Reroll()
        {
            foreach (var entity in _entityAspect.AllAliveUnitsFilter) _entityAspect.RerollUnit(entity);
        }
    }
}