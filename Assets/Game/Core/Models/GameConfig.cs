
using System.Collections.Generic;
using App.Extensions;
using Game.Features.Entity.Enums;
using Game.Libraries;
using UnityEngine;

namespace Game.Core.Models
{
    public class GameConfig
    {
        public GameConfig(InitData initData)
        {
            _initData = initData;
            _centerWorldPosition = new Vector2(Mathf.Lerp(_initData.worldMinPos.x, _initData.worldMaxPos.x, 0.5f), Mathf.Lerp(_initData.worldMinPos.y, _initData.worldMaxPos.y, 0.5f));
            
            if (!initData.colorSettings.IsNullOrEmpty())
            {
                foreach (var setting in initData.colorSettings)
                {
                    _allColors.Add(setting);
                    _colorSettings.Add(setting.Type, setting);
                }
            }
            if (!initData.sizeSettings.IsNullOrEmpty())
            {
                foreach (var setting in initData.sizeSettings)
                {
                    _allSizes.Add(setting);
                    _sizeSettings.Add(setting.Type, setting);
                }
            }
            if (!initData.formSettings.IsNullOrEmpty())
            {
                foreach (var setting in initData.formSettings)
                {
                    _allForms.Add(setting);
                    _formSettings.Add(setting.Type, setting);
                }
            }
        }
  
        private readonly Dictionary<UnitColorType, UnitColorSetting> _colorSettings = new(); 
        private readonly Dictionary<UnitSizeType, UnitSizeSetting> _sizeSettings = new(); 
        private readonly Dictionary<UnitFormType, UnitFormSetting> _formSettings = new();
        private readonly List<UnitFormSetting> _allForms = new();
        private readonly List<UnitSizeSetting> _allSizes = new();
        private readonly List<UnitColorSetting> _allColors = new();
        private readonly InitData _initData;
        private readonly Vector2 _centerWorldPosition;

        public float SimulationSpeed => _initData.simulationSpeed;
        public UnitStats BaseUnitStats => _initData.baseUnitStats;
        public MoveSettings MoveSettings => _initData.moveSettings;
        public AttackSettings AttackSettings => _initData.attackSettings;
        public BehaviourSettings BehaviourSettings => _initData.behaviourSettings;
        public Vector2 MinWorldPosition => _initData.worldMinPos;
        public Vector2 CenterWorldPosition => _centerWorldPosition;
        public Vector2 MaxWorldPosition => _initData.worldMaxPos;
        public float PhysicalSizeMultiply => _initData.physicalSizeMultiply;
        public int PlayerUnitsAmount => _initData.playerUnitsAmount;
        public int EnemyUnitsAmount => _initData.enemyUnitsAmount;
        public IReadOnlyList<UnitFormSetting> AllForms => _allForms;
        public IReadOnlyList<UnitSizeSetting> AllSizes => _allSizes;
        public IReadOnlyList<UnitColorSetting> AllColors => _allColors;

        public bool TryGetColorModifier(UnitColorType colorType, out UnitStats stats)
        {
            if (!_colorSettings.TryGetValue(colorType, out var setting))
            {
                stats = null;
                return false;
            }

            stats = setting.Modifier;
            return true;
        }

        public bool TryGetSizeModifier(UnitSizeType sizeType, out UnitStats stats)
        {
            if (!_sizeSettings.TryGetValue(sizeType, out var setting))
            {
                stats = null;
                return false;
            }

            stats = setting.Modifier;
            return true;
        }

        public bool TryGetFormModifier(UnitFormType sizeType, out UnitStats stats)
        {
            if (!_formSettings.TryGetValue(sizeType, out var setting))
            {
                stats = null;
                return false;
            }

            stats = setting.Modifier;
            return true;
        }
    }
}