namespace BattleFramework.Battle.Effects
{
    public readonly struct BuffDefinition
    {
        public BuffDefinition(
            BuffId id,
            float durationSeconds,
            float tickIntervalSeconds,
            float attackBonus,
            float periodicDamage)
        {
            Id = id;
            DurationSeconds = durationSeconds;
            TickIntervalSeconds = tickIntervalSeconds;
            AttackBonus = attackBonus;
            PeriodicDamage = periodicDamage;
        }

        public BuffId Id { get; }
        public float DurationSeconds { get; }
        public float TickIntervalSeconds { get; }
        public float AttackBonus { get; }
        public float PeriodicDamage { get; }
    }
}
