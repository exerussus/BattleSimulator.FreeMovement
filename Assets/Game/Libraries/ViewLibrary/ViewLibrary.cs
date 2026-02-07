using System.Collections.Generic;
using App.Abstractions;
using App.Extensions;
using Game.Features.Entity.Enums;
using Game.Features.Entity.MonoBehaviours;
using UnityEngine;

namespace Game.Libraries
{
    [CreateAssetMenu(fileName = "ViewLibrary", menuName = "Game/ViewLibrary")]
    public class ViewLibrary : ScriptableObject, IInitializable
    {
        [SerializeField] private ViewInfo[] viewInfos;

        private readonly Dictionary<UnitFormType, UnitView> _prefabs = new();
        
        public void Initialize()
        {
            if (viewInfos.IsNullOrEmpty()) return;
            
            _prefabs.Clear();
            
            foreach (var viewInfo in viewInfos)
            {
                _prefabs.Add(viewInfo.Form, viewInfo.Prefab);    
            }
        }

        public bool TryGetUnitPrefab(UnitFormType formType, out UnitView prefab)
        {
            return _prefabs.TryGetValue(formType, out prefab);
        }
    }
}