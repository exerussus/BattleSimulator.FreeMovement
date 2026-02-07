using System;
using System.Collections;
using System.Collections.Generic;

namespace Game.Features.GameEvents.Models
{
    public class EcsEventHandler
    {
        private IEventPool[] _pools = new IEventPool[8];
        private int _poolCount;
        
        public EventPool<T> CreatePool<T>() where T : struct, IGameEvent
        {
            var pool = new EventPool<T>();

            EnsureCapacity(_poolCount + 1);
            _pools[_poolCount++] = pool;

            return pool;
        }
        
        public EcsEventHandler RegisterPool<T>(EventPool<T> pool) where T : struct, IGameEvent
        {
            EnsureCapacity(_poolCount + 1);
            _pools[_poolCount++] = pool;
            return this;
        }

        public void Update()
        {
            for (var i = 0; i < _poolCount; i++) _pools[i].Update();
        }

        private void EnsureCapacity(int required)
        {
            if (_pools.Length >= required) return;

            var size = _pools.Length;
            while (size < required) size <<= 1;

            Array.Resize(ref _pools, size);
        }
    }
    
    public interface IEventPool
    {
        void Update();
    }
    
    public sealed class EventPool<T> : IEventPool, IEnumerable<T> where T : struct, IGameEvent
    {
        private T[] _writeBuffer = new T[16];
        private T[] _readBuffer  = new T[16];

        private int _writeCount;
        private int _readCount;
        
        public void Register(in T evt)
        {
            EnsureWriteCapacity(_writeCount + 1);
            _writeBuffer[_writeCount++] = evt;
        }
        
        public void Update()
        {
            (_readBuffer, _writeBuffer) = (_writeBuffer, _readBuffer);
            _readCount = _writeCount;
            _writeCount = 0;
        }

        private void EnsureWriteCapacity(int required)
        {
            if (_writeBuffer.Length >= required) return;

            var size = _writeBuffer.Length;
            while (size < required) size <<= 1;

            Array.Resize(ref _writeBuffer, size);
        }

        public Enumerator GetEnumerator() => new(_readBuffer, _readCount);

        IEnumerator<T> IEnumerable<T>.GetEnumerator() => GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public struct Enumerator : IEnumerator<T>
        {
            private readonly T[] _buffer;
            private readonly int _count;
            private int _index;

            public Enumerator(T[] buffer, int count)
            {
                _buffer = buffer;
                _count = count;
                _index = -1;
            }

            public bool MoveNext() => ++_index < _count;

            public T Current => _buffer[_index];
            object IEnumerator.Current => Current;

            public void Reset() => _index = -1;
            public void Dispose() { }
        }
    }

    public interface IGameEvent
    {
        
    }
}
