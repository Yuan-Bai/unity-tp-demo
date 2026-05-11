using System;

namespace BattleFramework.Data.Config
{
    [Serializable]
    public sealed class SkillConfigEntry
    {
        public string id;
        public string displayName;
        public float baseDamage;
        public float cooldown;
        public SkillEffectConfigEntry[] effects = Array.Empty<SkillEffectConfigEntry>();
    }
}
