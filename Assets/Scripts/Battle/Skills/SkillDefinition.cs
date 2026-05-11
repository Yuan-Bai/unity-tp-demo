namespace BattleFramework.Battle.Skills
{
    public readonly struct SkillDefinition
    {
        public SkillDefinition(
            SkillId id,
            string displayName,
            float baseDamage,
            float cooldownSeconds,
            SkillEffectDefinition[] effects = null)
        {
            Id = id;
            DisplayName = displayName;
            BaseDamage = baseDamage;
            CooldownSeconds = cooldownSeconds;
            Effects = effects;
        }

        public SkillId Id { get; }
        public string DisplayName { get; }
        public float BaseDamage { get; }
        public float CooldownSeconds { get; }
        public SkillEffectDefinition[] Effects { get; }
    }
}
