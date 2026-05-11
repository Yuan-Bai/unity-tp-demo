using System;
using BattleFramework.Battle.Effects;
using BattleFramework.Battle.Entities;
using BattleFramework.Battle.Skills;

namespace BattleFramework.Battle.Triggers
{
    public sealed class TriggerSystem
    {
        private readonly EffectSystem _effectSystem;

        public TriggerSystem(EffectSystem effectSystem)
        {
            _effectSystem = effectSystem ?? throw new ArgumentNullException(nameof(effectSystem));
        }

        public int ProcessSkillCast(UnitEntity caster, UnitEntity target, in SkillDefinition definition)
        {
            return _effectSystem.ApplySkillEffects(caster, target, in definition);
        }
    }
}
