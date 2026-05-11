using BattleFramework.Battle.Skills;
using BattleFramework.Core.Events;

namespace BattleFramework.Battle.Events
{
    public readonly struct UnitDamagedEvent : IGameEvent
    {
        public UnitDamagedEvent(int sourceUnitId, int targetUnitId, SkillId skillId, int damage)
        {
            SourceUnitId = sourceUnitId;
            TargetUnitId = targetUnitId;
            SkillId = skillId;
            Damage = damage;
        }

        public int SourceUnitId { get; }
        public int TargetUnitId { get; }
        public SkillId SkillId { get; }
        public int Damage { get; }
    }
}
