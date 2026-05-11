using BattleFramework.Core.Events;

namespace BattleFramework.Battle.Events
{
    public readonly struct EnterFinishWindowEvent : IGameEvent
    {
        public EnterFinishWindowEvent(bool isEnter)
        {
            IsEnter = isEnter;
        }

        public bool IsEnter { get; }
    }
}
