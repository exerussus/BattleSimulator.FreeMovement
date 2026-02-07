
using System.Collections.Generic;
using Game.Features.Entity.MonoBehaviours;
using UnityEngine;

namespace Game.Features.Entity.Models
{
    public class UnitObjectPool
    {
        private readonly List<UnitObject> _all = new();
        private readonly Queue<UnitObject> _queue = new();
        
        public UnitObject Get()
        {
            if (!_queue.TryDequeue(out var view))
            {
                view = new GameObject().AddComponent<UnitObject>();
                _all.Add(view);
                return view;
            }
            
            view.gameObject.SetActive(true);
            return view;
        }

        public void Release(UnitObject @object)
        {
            @object.gameObject.SetActive(false);
            @object.Reset();
            _queue.Enqueue(@object);
        }

        public void Dispose()
        {
            foreach (var unitView in _all)
            {
                if (unitView != null && unitView.gameObject != null) Object.Destroy(unitView.gameObject);
            }
        }
    }
}