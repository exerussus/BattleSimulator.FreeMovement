using System.Collections.Generic;
using Game.Features.Entity.Enums;
using Game.Features.Entity.MonoBehaviours;
using Game.Libraries;
using UnityEngine;

namespace Game.Features.Entity.Models
{
    public class FormViewPool
    {
        private readonly List<UnitView> _all = new();
        private readonly Dictionary<UnitFormType, Queue<UnitView>> _queues = new();

        private ViewLibrary _viewLibrary;
        
        public void Initialize(ViewLibrary viewLibrary)
        {
            _viewLibrary = viewLibrary;
        }
        
        public UnitView Get(UnitFormType form)
        {
            if (!_queues.TryGetValue(form, out var queue))
            {
                _queues[form] = queue = new Queue<UnitView>();
            }
            
            if (!queue.TryDequeue(out var view))
            {
                if (_viewLibrary.TryGetUnitPrefab(form, out var prefab))
                {
                    view = Object.Instantiate(prefab);
                    _all.Add(view);
                }
                return view;
            }
            
            view.gameObject.SetActive(true);
            return view;
        }

        public void Release(UnitFormType form, UnitView view)
        {
            view.gameObject.SetActive(false);
            view.transform.SetParent(null);
            _queues[form].Enqueue(view);
        }

        public void Dispose()
        {
            foreach (var mesh in _all)
            {
                if (mesh != null && mesh.gameObject != null) Object.Destroy(mesh.gameObject);
            }
            _queues.Clear();
            _all.Clear();
        }
    }
}