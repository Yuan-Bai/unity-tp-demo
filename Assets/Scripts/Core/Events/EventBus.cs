using System;
using System.Collections.Generic;

namespace BattleFramework.Core.Events
{
    public sealed class EventBus : IEventBus
    {
        private readonly Dictionary<Type, IHandlerList> _handlerLists = new Dictionary<Type, IHandlerList>();

        public void Subscribe<T>(Action<T> handler) where T : struct, IGameEvent
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            var eventType = typeof(T);
            if (!_handlerLists.TryGetValue(eventType, out var handlerList))
            {
                handlerList = new HandlerList<T>();
                _handlerLists[eventType] = handlerList;
            }

            ((HandlerList<T>)handlerList).Add(handler);
        }

        public void Unsubscribe<T>(Action<T> handler) where T : struct, IGameEvent
        {
            if (handler == null)
            {
                return;
            }

            var eventType = typeof(T);
            if (!_handlerLists.TryGetValue(eventType, out var handlerList))
            {
                return;
            }

            var typedList = (HandlerList<T>)handlerList;
            typedList.Remove(handler);
            if (typedList.IsEmpty)
            {
                _handlerLists.Remove(eventType);
            }
        }

        public void Publish<T>(in T gameEvent) where T : struct, IGameEvent
        {
            if (!_handlerLists.TryGetValue(typeof(T), out var handlerList))
            {
                return;
            }

            ((HandlerList<T>)handlerList).Publish(in gameEvent);
        }

        private interface IHandlerList
        {
            bool IsEmpty { get; }
        }

        private sealed class HandlerList<T> : IHandlerList where T : struct, IGameEvent
        {
            private readonly List<Action<T>> _handlers = new List<Action<T>>(4);

            public bool IsEmpty => _handlers.Count == 0;

            public void Add(Action<T> handler)
            {
                if (!_handlers.Contains(handler))
                {
                    _handlers.Add(handler);
                }
            }

            public void Remove(Action<T> handler)
            {
                _handlers.Remove(handler);
            }

            public void Publish(in T gameEvent)
            {
                for (var i = 0; i < _handlers.Count; i++)
                {
                    _handlers[i].Invoke(gameEvent);
                }
            }
        }
    }
}
