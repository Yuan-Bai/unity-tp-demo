using System;

namespace BattleFramework.Data.Config
{
    [Serializable]
    public sealed class SkillConfigCollection
    {
        public SkillConfigEntry[] skills = Array.Empty<SkillConfigEntry>();
    }
}
