using System;

namespace BattleFramework.Data.Config
{
    [Serializable]
    public sealed class SkillEffectConfigEntry
    {
        public string type;
        public string target;
        public float baseDamage;
        public BuffConfigEntry buff;
    }
}
