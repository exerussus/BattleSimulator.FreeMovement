
using System;
using App.Abstractions;
using App.Enums;
using App.Models.DI;
using Cysharp.Threading.Tasks;
using Game.Starter;
using LitMotion;
using UnityEngine;
using UnityEngine.UI;

namespace App.Pages
{
    public class GamePage : AppPage
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Slider simulationSpeedSlider;

        [Inject] private readonly AppContext _appContext;
        [Inject] private readonly AppRunner _appRunner;
        [Inject] private readonly DependenciesContainer _container;

        public override PageType PageType => PageType.Game;
        protected override CanvasGroup CanvasGroup => canvasGroup;
        protected override MotionHandle ActivationHandle { get; set; }

        private string _sessionId;

        private const float MinSimulationSpeed = 1f;
        private const float MaxSimulationSpeed = 10f;

        public override void Initialize()
        {
            simulationSpeedSlider.onValueChanged.AddListener(OnValueChanged);
        }

        public override UniTask OnActivate()
        {
            var value = (_appContext.gameInitData.simulationSpeed - MinSimulationSpeed) / (MaxSimulationSpeed - MinSimulationSpeed);
            simulationSpeedSlider.value = Mathf.Clamp(value, 0, 1);
            return  UniTask.CompletedTask;
        }

        private void OnValueChanged(float value)
        {
            _appContext.gameInitData.simulationSpeed = MinSimulationSpeed + (MaxSimulationSpeed - MinSimulationSpeed) * value;
        }

        protected override void OnLoadDone()
        {
            var game = new GameObject("[GAME STARTER]").AddComponent<GameStarter>();
            _sessionId = Guid.NewGuid().ToString();
            game.OnGameOver += OnGameOver;
            game.Run(_appContext.gameInitData, transform, _container, true);
        }

        private void OnGameOver(ResultData data)
        {
            _appContext.lastGameResults.sessionId = _sessionId;
            _appContext.lastGameResults.resultData = data;
            
            _appRunner.OpenPopup(PopupType.GameStatistic);
        }
    }
}