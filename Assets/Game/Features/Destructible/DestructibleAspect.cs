using App.Models.DI;
using Game.Core.Abstractions;
using Game.Core.Extensions;
using Game.Core.Models;
using Game.Features.Destructible.Systems;
using Game.Features.Entity;
using Game.Features.Events;
using Game.Features.GameEvents;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Features.Destructible
{
    public class DestructibleAspect : IGameAspect
    {
        [Inject] public readonly EntityAspect EntityAspect;
        [Inject] public readonly GameTime GameTime;
        [Inject] public readonly GameConfig GameConfig;
        [Inject] public readonly GameEventsAspect EventAspect;
        [Inject] public readonly EcsPool<DestructibleData.AttackDamage> AttackDamage;
        [Inject] public readonly EcsPool<DestructibleData.AttackSpeed> AttackSpeed;
        [Inject] public readonly EcsPool<DestructibleData.Health> Health;
        [Inject] public readonly EcsPool<DestructibleData.AttackRange> AttackRange;
        [Inject] public readonly EcsPool<DestructibleData.AttackCooldown> AttackCooldown;

        public void Init(EcsWorld world, EcsSystems systems, DependenciesContainer container)
        {
            systems.Add(new DestructibleUnitInitSystem());
            systems.Add(new KillRegisterSystem());
            systems.Add(new AttackCooldownSystem());
        }

        /// <summary>
        /// Вызов атаки с наложением кулдауна. Можно вызывать даже если уже есть кулдаун - это на совести вызывающего, так как
        /// в будущем могут быть механики двойных аттак, контр-ударов и т.д.
        /// </summary>
        public void AttackUnit(int originEntity, int targetEntity)
        {
            if (EntityAspect.DestroyProcess.Has(originEntity))
            {
                Debug.LogError($"DestructibleAspect.AttackUnit ERROR | Origin is dead.");
                return;
            }
            
            if (EntityAspect.DestroyProcess.Has(targetEntity))
            {
                Debug.LogError($"DestructibleAspect.AttackUnit ERROR | Target is dead.");
                return;
            }
            
            ref var attackSpeed = ref AttackSpeed.Get(originEntity);
            ref var attackCooldown = ref AttackCooldown.AddOrGet(originEntity);
            attackCooldown.EndTime = GameTime.Time + attackSpeed.Value * GameConfig.AttackSettings.CooldownPerSpeedUnit;
            
            ref var attackDamage = ref AttackDamage.Get(originEntity);
            ref var health = ref Health.Get(targetEntity);

            health.Current -= attackDamage.Value;
            
            // Мы вызываем два ивента подряд из-за того, что в данной реализации нет необходимости разделять анимацию и регистрацию.
            // Обычно это находится в разных местах.
            
            EventAspect.OnUnitAttack.Register(new GameEvent.OnUnitAttack
            {
                OriginEntity = originEntity,
                TargetEntity = targetEntity
            });
            
            EventAspect.OnUnitTakenDamage.Register(new GameEvent.OnUnitTakenDamage
            {
                OriginEntity = originEntity,
                TargetEntity = targetEntity,
                Damage = attackDamage.Value
            });
        }
    }
}