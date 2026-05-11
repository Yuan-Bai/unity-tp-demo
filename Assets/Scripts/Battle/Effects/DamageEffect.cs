using BattleFramework.Battle.Skills;

namespace BattleFramework.Battle.Effects
{
    public readonly struct DamageEffect
    {
        public DamageEffect(SkillId skillId, float baseDamage)
        {
            SkillId = skillId;
            BaseDamage = baseDamage;
        }

        public SkillId SkillId { get; }
        public float BaseDamage { get; }
    }
}
