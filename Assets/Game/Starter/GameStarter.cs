
using System;
using App.Models.DI;
using Game.Core.Abstractions;
using Game.Core.Models;
using Game.Features.Ui.MonoBehaviours;
using Game.Libraries;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Starter
{
    public class GameStarter : MonoBehaviour
    {
        private bool _isStarted;
        private GameTime _time;
        private GameConfig _gameConfig;
        private DependenciesContainer _localContainer;
        private IGameAspect[] _aspects;
        private EcsWorld _world;
        private EcsSystems _systems;
        private GameUiPanel _gameUiPanel;
        private float _stopGameTime;
        private float _autoDestroyDelay;
        private bool _autoDestroyOnGameOver;

        public event Action<ResultData> OnGameOver;
        
        public void Run(InitData initData, Transform uiParent, DependenciesContainer mainContainer, bool autoDestroyOnGameOver, float autoDestroyDelay = 2f)
        {
            var gameUiPrefab = Resources.Load<GameObject>("Game UI");
            _gameUiPanel = Instantiate(gameUiPrefab, uiParent).GetComponent<GameUiPanel>();
            _autoDestroyOnGameOver = autoDestroyOnGameOver;
            _autoDestroyDelay = autoDestroyDelay;
            _stopGameTime = -1;
            _localContainer = new DependenciesContainer(mainContainer); // Создаём локальный контейнер, чтобы не засорять главный локальными ссылками.
            _gameConfig = new GameConfig(initData);                     // Создаём конфиги для конкретной игры.
            _time = new();
            _world = new();
            _aspects = FeaturesRegister.RegisterAll();                  // Получаем из реестра все актуальные фичи.
            var poolInjector = new PoolInjector(_world);                // Вспомогающий класс для удобного неявного создания EcsPools с атрибутом [Inject]
            _systems = new EcsSystems(_world);
            
            _localContainer.Add
            (
                _time,
                _world,
                _gameConfig,
                _gameUiPanel,
                this
            );
            
            foreach (var aspect in _aspects) _localContainer.Add(aspect);
            foreach (var aspect in _aspects) aspect.OnInitializeData(initData, _localContainer);
            foreach (var aspect in _aspects) aspect.PreInject(_localContainer);
            foreach (var aspect in _aspects) _localContainer.TryProvideFields(aspect);
            foreach (var aspect in _aspects) _localContainer.TryInjectFields(aspect, poolInjector.TryInjectEcsPoolFields);
            foreach (var aspect in _aspects) aspect.PreInit(_localContainer);
            foreach (var aspect in _aspects) aspect.Init(_world, _systems, _localContainer);

            foreach (var system in _systems.GetAllSystems())
            {
#if DEBUG
                // Запрет на провайд из систем - это намеренное архитектурное решение.
                // Любые объекта для провайда должны быть в аспекте, иначе возникает путаница.
                _localContainer.TryInvokeExceptionOnProvideFields(system, "ECS Системы не могут провайдить объекты.");
#endif
                _localContainer.TryInjectFields(system, poolInjector.TryInjectEcsPoolFields);
            }
            
            _systems.Init();
            poolInjector.Clear();
            _isStarted = true;
        }
        
        public void Stop()
        {
            foreach (var aspect in _aspects) aspect.Destroy();
            _world.Destroy();
            _time = null;
            _systems = null;
            _aspects = null;
            _world = null;
            _isStarted = false;
            Destroy(_gameUiPanel.gameObject);
            if (_autoDestroyOnGameOver) Destroy(gameObject);
        }

        public void Update()
        {
            if (!_isStarted) return;

            if (_stopGameTime > 0)
            {
                if (_stopGameTime < Time.time) Stop();
                return;
            }
            
            _time.Update(Time.deltaTime * _gameConfig.SimulationSpeed);
            _systems.Run();
        }

        public void InvokeGameOver(ResultData results)
        {
            OnGameOver?.Invoke(results);
            _stopGameTime = Time.time + _autoDestroyDelay;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!_isStarted) return;
            foreach (var aspect in _aspects) aspect.OnDrawGizmos();
        }
#endif
    }
}