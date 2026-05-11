using System;

namespace BattleFramework.Core.Events
{
    public interface IEventBus
    {
        /// <summary>
        /// 订阅事件，使用泛型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="handler"></param>
        void Subscribe<T>(Action<T> handler) where T : struct, IGameEvent;
        void Unsubscribe<T>(Action<T> handler) where T : struct, IGameEvent;
        void Publish<T>(in T gameEvent) where T : struct, IGameEvent;
    }
}
