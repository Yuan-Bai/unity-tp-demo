using System;
using BattleFramework.Battle.Combat;
using BattleFramework.Battle.Entities;
using BattleFramework.Battle.Skills;
using UnityEngine;

namespace BattleFramework.Battle.Effects
{
    public sealed class EffectSystem
    {
        private readonly CombatResolver _combatResolver;
        private readonly BuffSystem _buffSystem;

        public EffectSystem(CombatResolver combatResolver, BuffSystem buffSystem)
        {
            _combatResolver = combatResolver ?? throw new ArgumentNullException(nameof(combatResolver));
            _buffSystem = buffSystem ?? throw new ArgumentNullException(nameof(buffSystem));
        }

        public int ApplySkillEffects(UnitEntity caster, UnitEntity target, in SkillDefinition definition)
        {
            if (caster == null || target == null)
            {
                return 0;
            }

            var totalDamage = 0;
            var effects = definition.Effects;
            if (effects == null || effects.Length == 0)
            {
                var legacyDamageEffect = new DamageEffect(definition.Id, definition.BaseDamage);
                return _combatResolver.ResolveDamage(caster, target, in legacyDamageEffect);
            }

            for (var i = 0; i < effects.Length; i++)
            {
                var effect = effects[i];
                var effectTarget = ResolveTarget(caster, target, effect.Target);
                if (effectTarget == null)
                {
                    continue;
                }

                switch (effect.EffectType)
                {
                    case SkillEffectType.Damage:
                    {
                        var damageEffect = new DamageEffect(definition.Id, Mathf.Max(0f, effect.BaseDamage));
                        totalDamage += _combatResolver.ResolveDamage(caster, effectTarget, in damageEffect);
                        break;
                    }
                    case SkillEffectType.ApplyBuff:
                    {
                        var bd = effect.BuffDefinition;
                        _buffSystem.ApplyOrRefresh(caster, effectTarget, bd, definition.Id);
                        break;
                    }
                }
            }

            return totalDamage;
        }

        private static UnitEntity ResolveTarget(UnitEntity caster, UnitEntity target, SkillEffectTarget effectTarget)
        {
            return effectTarget == SkillEffectTarget.Caster ? caster : target;
        }
    }
}
