using App.Models.DI;
using Game.Core.Abstractions;
using Game.Features.Events;
using Game.Features.GameEvents;
using Game.Features.Match.Models;
using Game.Features.Match.Systems;
using Game.Starter;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Features.Match
{
    public class MatchAspect : IGameAspect
    {
        [Inject] public readonly GameEventsAspect EventAspect;
        
        [Inject] private readonly GameStarter _gameStarter;

        private readonly MatchStatistics.Handle _matchStatisticsHandle = new();
        private readonly MatchState.Handle _matchStateHandle = new();

        public MatchStatistics MatchStatistics { get; private set; }
        public MatchState MatchState { get; private set; }

        public void PreInject(DependenciesContainer container)
        {
            MatchStatistics = new(_matchStatisticsHandle);
            MatchState = new(_matchStateHandle);
        }

        public void Init(EcsWorld world, EcsSystems systems, DependenciesContainer container)
        {
            systems.Add(new UnitsCountSystem(_matchStateHandle));
            systems.Add(new StatisticsSystem(_matchStatisticsHandle));
            systems.Add(new GameOverSystem());
        }

        public void StartBattle()
        {
            if (_matchStateHandle.BattleStarted) return;
            _matchStateHandle.BattleStarted = true;
            
            EventAspect.OnBattleStart.Register(new GameEvent.OnBattleStart());
        }

        public void StopBattle(bool isPlayerWon)
        {
            if (!_matchStateHandle.BattleStarted) return;
            _matchStateHandle.BattleStarted = false;
            
            EventAspect.OnBattleEnd.Register(new GameEvent.OnBattleEnd { IsPlayerWon = isPlayerWon });
            
            _gameStarter.InvokeGameOver(new ResultData
            {
                playerWon = isPlayerWon,
                playerStartUnitsAmount = _matchStatisticsHandle.StartedPlayerUnits,
                enemyStartUnitsAmount = _matchStatisticsHandle.StartedEnemyUnits,
                playerDealDamage = _matchStatisticsHandle.PlayerUnitTotalDamage,
                playerTakenDamage =  _matchStatisticsHandle.EnemyUnitTotalDamage
            });
        }
    }
}