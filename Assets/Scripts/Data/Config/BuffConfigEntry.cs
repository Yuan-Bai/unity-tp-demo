using System;

namespace BattleFramework.Data.Config
{
    [Serializable]
    public sealed class BuffConfigEntry
    {
        public string id;
        public float duration;
        public float tickInterval;
        public float attackBonus;
        public float periodicDamage;
    }
}
