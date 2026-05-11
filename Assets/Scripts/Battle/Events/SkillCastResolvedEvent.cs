using BattleFramework.Battle.Skills;
using BattleFramework.Core.Events;

namespace BattleFramework.Battle.Events
{
    public readonly struct SkillCastResolvedEvent : IGameEvent
    {
        public SkillCastResolvedEvent(int casterId, int targetId, SkillId skillId, int damage)
        {
            CasterId = casterId;
            TargetId = targetId;
            SkillId = skillId;
            Damage = damage;
        }

        public int CasterId { get; }
        public int TargetId { get; }
        public SkillId SkillId { get; }
        public int Damage { get; }
    }
}
