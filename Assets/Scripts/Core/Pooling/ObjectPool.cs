using System;
using System.Collections.Generic;

namespace BattleFramework.Core.Pooling
{
    public sealed class ObjectPool<T> : IObjectPool<T> where T : class
    {
        private readonly Stack<T> _items;
        private readonly Func<T> _factory;
        private readonly Action<T> _onGet;
        private readonly Action<T> _onRelease;

        public ObjectPool(Func<T> factory, Action<T> onGet = null, Action<T> onRelease = null, int initialCapacity = 0)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
            _onGet = onGet;
            _onRelease = onRelease;
            _items = new Stack<T>(Math.Max(0, initialCapacity));
        }

        public int CountInactive => _items.Count;

        public T Get()
        {
            var item = _items.Count > 0 ? _items.Pop() : _factory();
            _onGet?.Invoke(item);
            return item;
        }

        public void Release(T item)
        {
            if (item == null)
            {
                return;
            }

            _onRelease?.Invoke(item);
            _items.Push(item);
        }
    }
}
