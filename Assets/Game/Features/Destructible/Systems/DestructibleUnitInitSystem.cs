using App.Models.DI;
using Game.Core.Extensions;
using Game.Core.Models;
using Game.Features.Entity;
using Game.Libraries;
using Leopotam.EcsLite;

namespace Game.Features.Destructible.Systems
{
    public class DestructibleUnitInitSystem : IEcsPreInitSystem
    {
        [Inject] private readonly DestructibleAspect _destructibleAspect;
        [Inject] private readonly GameConfig _gameConfig;
        [Inject] private readonly EntityAspect _entityAspect;
        
        public void PreInit(IEcsSystems systems)
        {
            _entityAspect.OnUnitCustomization += OnUnitCustomization;
        }

        private void OnUnitCustomization(int entity)
        {
            ref var unitInfo = ref _entityAspect.UnitInfo.Get(entity);
            
            ref var health = ref _destructibleAspect.Health.AddOrGet(entity);
            health.Max = health.Current = _gameConfig.BaseUnitStats.GetHealth(unitInfo.Form.Modifier, unitInfo.Size.Modifier, unitInfo.Color.Modifier);

            ref var attackDamage = ref _destructibleAspect.AttackDamage.AddOrGet(entity);
            attackDamage.Value = _gameConfig.BaseUnitStats.GetAttackDamage(unitInfo.Form.Modifier, unitInfo.Size.Modifier, unitInfo.Color.Modifier);

            ref var attackSpeed = ref _destructibleAspect.AttackSpeed.AddOrGet(entity);
            attackSpeed.Value = _gameConfig.BaseUnitStats.GetAttackSpeed(unitInfo.Form.Modifier, unitInfo.Size.Modifier, unitInfo.Color.Modifier);

            ref var attackRange = ref _destructibleAspect.AttackRange.AddOrGet(entity);
            attackRange.Value = _gameConfig.AttackSettings.MeleeAttackDistance;
        }
    }
}