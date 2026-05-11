using BattleFramework.Battle.Effects;

namespace BattleFramework.Battle.Skills
{
    public readonly struct SkillEffectDefinition
    {
        public SkillEffectDefinition(
            SkillEffectType effectType,
            SkillEffectTarget target,
            float baseDamage,
            in BuffDefinition buffDefinition)
        {
            EffectType = effectType;
            Target = target;
            BaseDamage = baseDamage;
            BuffDefinition = buffDefinition;
        }

        public SkillEffectType EffectType { get; }
        public SkillEffectTarget Target { get; }
        public float BaseDamage { get; }
        public BuffDefinition BuffDefinition { get; }
    }
}
