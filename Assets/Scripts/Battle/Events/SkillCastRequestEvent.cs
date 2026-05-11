using BattleFramework.Battle.Skills;
using BattleFramework.Core.Events;

namespace BattleFramework.Battle.Events
{
    public readonly struct SkillCastRequestEvent : IGameEvent
    {
        public SkillCastRequestEvent(int casterId, int targetId, SkillId skillId)
        {
            CasterId = casterId;
            TargetId = targetId;
            SkillId = skillId;
        }

        public int CasterId { get; }
        public int TargetId { get; }
        public SkillId SkillId { get; }
    }
}
