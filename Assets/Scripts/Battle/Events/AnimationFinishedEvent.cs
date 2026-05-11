using BattleFramework.Core.Events;

namespace BattleFramework.Battle.Events
{
    public readonly struct AnimationFinishedEvent : IGameEvent
    {
        public AnimationFinishedEvent(bool isFinished)
        {
            IsFinished = isFinished;
        }

        public bool IsFinished { get; }
    }
}
