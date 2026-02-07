using System.Collections.Generic;
using App.Models.DI;
using Game.Core.Models;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Features.Entity.Systems
{
    public class EntitiesInitSystem : IEcsInitSystem, IEcsRunSystem
    {
        [Inject] public readonly EntityAspect EntityAspect;
        [Inject] public readonly GameConfig GameConfig;

        private readonly List<Vector3> _enemySpawns = new();
        private readonly List<Vector3> _playerSpawns = new();

        private bool _playerSpawnTurn;
        private bool _spawnDone;
        
        public void Init(IEcsSystems systems)
        {
            var offset = new Vector2(10, 10);
            var startPos = GameConfig.MinWorldPosition + offset;
            var posMin = new Vector2(startPos.x - 5, startPos.y - 5);
            var posMax = new Vector2(startPos.x + 5, startPos.y + 5);
            
            for (int i = 0; i < GameConfig.PlayerUnitsAmount; i++)
            {
                var position = new Vector3(Random.Range(posMin.x, posMax.x), 0, Random.Range(posMin.y, posMax.y));
                _playerSpawns.Add(position);
            }

            const float distance = 15f;
            
            posMin.y += distance;
            posMax.y += distance;
            
            for (int i = 0; i < GameConfig.EnemyUnitsAmount; i++)
            {
                var position = new Vector3(Random.Range(posMin.x, posMax.x), 0, Random.Range(posMin.y, posMax.y));
                _enemySpawns.Add(position);
            }
        }

        public void Run(IEcsSystems systems)
        {
            if (_spawnDone) return;
            
            if (_playerSpawnTurn)
            {
                if (_enemySpawns.Count > 0) _playerSpawnTurn = false;
                var index = _playerSpawns.Count - 1;
                var pos = _playerSpawns[index];
                _playerSpawns.RemoveAt(index);
                EntityAspect.CreateRandomUnit(true, pos);
            }
            else
            {
                if (_playerSpawns.Count > 0) _playerSpawnTurn = true;
                var index = _enemySpawns.Count - 1;
                var pos = _enemySpawns[index];
                _enemySpawns.RemoveAt(index);
                EntityAspect.CreateRandomUnit(false, pos);
            }

            _spawnDone = _enemySpawns.Count == 0 && _playerSpawns.Count == 0;
        }
    }
}