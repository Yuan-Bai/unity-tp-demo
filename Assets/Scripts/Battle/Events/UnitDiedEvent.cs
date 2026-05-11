using BattleFramework.Core.Events;

namespace BattleFramework.Battle.Events
{
    public readonly struct UnitDiedEvent : IGameEvent
    {
        public UnitDiedEvent(int unitId)
        {
            UnitId = unitId;
        }

        public int UnitId { get; }
    }
}
