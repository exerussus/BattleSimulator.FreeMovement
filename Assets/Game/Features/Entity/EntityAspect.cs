using System;
using App.Extensions;
using App.Models.DI;
using Game.Core.Abstractions;
using Game.Core.Models;
using Game.Features.Entity.Models;
using Game.Features.Entity.Systems;
using Game.Features.Events;
using Game.Features.GameEvents;
using Game.Libraries;
using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Features.Entity
{
    public class EntityAspect : IGameAspect
    {
        [Inject] public readonly EcsPool<EntityData.UnitObject> UnitObject;
        [Inject] public readonly EcsPool<EntityData.UnitInfo> UnitInfo;
        [Inject] public readonly EcsPool<EntityData.PlayerMark> PlayerMark;
        [Inject] public readonly EcsPool<EntityData.DestroyProcess> DestroyProcess;
        [Inject] public readonly ViewLibrary ViewLibrary;
        [Inject] public readonly GameConfig GameConfig;
        [Inject] public readonly GameEventsAspect EventsAspect;
        [Inject] public readonly GameTime GameTime;
        [Inject] public readonly EcsWorld World;

        public EcsFilter AllAliveUnitsFilter { get; private set; }

        private readonly UnitObjectPool _unitObjectPool = new();
        private readonly FormViewPool _formViewPool = new();

        public event Action<int> OnUnitCreated;
        public event Action<int> OnUnitCustomization;
        public event Action<int> OnUnitPostCreated;
        public event Action<int> OnUnitDestroy;
        public event Action<int> OnUnitDestroyImmediate;

        private const float DestroyProcessDelay = 1f;
        
        public void Init(EcsWorld world, EcsSystems systems, DependenciesContainer container)
        {
            AllAliveUnitsFilter = world.Filter<EntityData.UnitObject>().Exc<EntityData.DestroyProcess>().End();
            _formViewPool.Initialize(ViewLibrary);

            systems.Add(new EntitiesInitSystem());
            systems.Add(new DestroySystem());
        }

        public void Destroy()
        {
            _unitObjectPool.Dispose();
            _formViewPool.Dispose();
            OnUnitCreated = null;
            OnUnitPostCreated = null;
            OnUnitCustomization = null;
            OnUnitDestroy = null;
            OnUnitDestroyImmediate = null;
        }

        public void CreateRandomUnit(bool playerFaction, Vector3 position)
        {
            var form = GameConfig.AllForms.GetRandom();
            var size = GameConfig.AllSizes.GetRandom();
            var color = GameConfig.AllColors.GetRandom();

            CreateUnit(playerFaction, form, size, color, position);
        }
        
        public void CreateUnit(bool playerFaction, UnitFormSetting form, UnitSizeSetting size, UnitColorSetting color, Vector3 position)
        {
            var entity = World.NewEntity();
            var faction = playerFaction ? "Player" : "Enemy";
            var unitObject = _unitObjectPool.Get();
            unitObject.transform.position = position;
            unitObject.name = $"{form.Type.ToString()} : {size.Type.ToString()} : {color.Type.ToString()} : {faction} : {entity}";
            var view = _formViewPool.Get(form);
            unitObject.ShowView(view, color.Color, size.PhysicalScaleMultiply * GameConfig.PhysicalSizeMultiply);

            ref var unitViewData = ref UnitObject.Add(entity);
            unitViewData.Value = unitObject;

            ref var unitInfoData = ref UnitInfo.Add(entity);
            unitInfoData.Color = color;
            unitInfoData.Size = size;
            unitInfoData.Form = form;

            if (playerFaction) PlayerMark.Add(entity);
            
            OnUnitCreated?.Invoke(entity);
            OnUnitCustomization?.Invoke(entity);
            OnUnitPostCreated?.Invoke(entity);
            
            EventsAspect.OnUnitCreated.Register(new GameEvent.OnUnitCreated { UnitEntity = entity });
        }
        
        public void RerollUnit(int entity)
        {
            ref var unitObject = ref UnitObject.Get(entity);
            ref var unitInfo = ref UnitInfo.Get(entity);
            var oldForm = unitInfo.Form.Type;
            unitInfo.Size = GameConfig.AllSizes.GetRandom();
            unitInfo.Form = GameConfig.AllForms.GetRandom();
            unitInfo.Color = GameConfig.AllColors.GetRandom();
            
            var view = unitObject.Value.View;
            
            if (oldForm != unitInfo.Form.Type)
            {
                _formViewPool.Release(oldForm, unitObject.Value.View);
                view = _formViewPool.Get(unitInfo.Form.Type);
            }
            
            unitObject.Value.ShowView(view, unitInfo.Color.Color, unitInfo.Size.PhysicalScaleMultiply * GameConfig.PhysicalSizeMultiply);
            
            OnUnitCustomization?.Invoke(entity);
        }
        
        public void DestroyUnit(int entity)
        {
            if (DestroyProcess.Has(entity))
            {
                Debug.LogError($"EntityAspect.DestroyUnit ERROR | Entity already in destroy process.");
                return;
            }

            ref var destroyProcess = ref DestroyProcess.Add(entity);
            destroyProcess.EndTime = GameTime.Time + DestroyProcessDelay;
            OnUnitDestroy?.Invoke(entity);
            EventsAspect.OnUnitDestroy.Register(new GameEvent.OnUnitDestroy { UnitEntity = entity });
        }
        
        public void DestroyUnitImmediate(int entity)
        {
            ref var unitData = ref UnitObject.Get(entity);
            ref var unitInfoData = ref UnitInfo.Get(entity);

            OnUnitDestroyImmediate?.Invoke(entity);
            
            _formViewPool.Release(unitInfoData.Form, unitData.Value.View);
            _unitObjectPool.Release(unitData.Value);
            World.DelEntity(entity);
        }
    }
}