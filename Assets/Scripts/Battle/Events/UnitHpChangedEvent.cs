using BattleFramework.Core.Events;

namespace BattleFramework.Battle.Events
{
    public readonly struct UnitHpChangedEvent : IGameEvent
    {
        public UnitHpChangedEvent(int unitId, int currentHp, int maxHp)
        {
            UnitId = unitId;
            CurrentHp = currentHp;
            MaxHp = maxHp;
        }

        public int UnitId { get; }
        public int CurrentHp { get; }
        public int MaxHp { get; }
    }
}
