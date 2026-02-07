using System;
using System.Collections.Generic;
using Leopotam.EcsLite;

namespace Game.Core.Models
{
    public class PoolInjector
    {
        public PoolInjector(EcsWorld world)
        {
            _world = world;
        }

        private readonly EcsWorld _world;
        private readonly Dictionary<Type, object> _pools = new();

        public (bool isError, object instance) TryInjectEcsPoolFields(Type type)
        {
            if (!type.IsGenericType) return (true, null);

            var genericDef = type.GetGenericTypeDefinition();

            if (genericDef != typeof(EcsPool<>)) return (true, null);

            if (_pools.TryGetValue(type, out var cached)) return (false, cached);

            var componentType = type.GetGenericArguments()[0];

            var getPoolMethod = typeof(EcsWorld).GetMethod(nameof(EcsWorld.GetPool))?.MakeGenericMethod(componentType);

            if (getPoolMethod == null) return (true, null);

            var pool = getPoolMethod.Invoke(_world, null);

            _pools[type] = pool;

            return (false, pool);
        }

        public void Clear()
        {
            _pools.Clear();
        }
    }
}