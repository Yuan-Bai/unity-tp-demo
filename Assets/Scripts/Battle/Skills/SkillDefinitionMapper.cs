using System;
using System.Collections.Generic;
using BattleFramework.Battle.Effects;
using BattleFramework.Data.Config;
using UnityEngine;

namespace BattleFramework.Battle.Skills
{
    public static class SkillDefinitionMapper
    {
        public static List<SkillDefinition> BuildDefinitions(SkillConfigCollection collection, Action<string> warn = null)
        {
            var definitions = new List<SkillDefinition>();
            if (collection?.skills == null)
            {
                definitions.Add(CreateDefaultBasicAttackDefinition());
                return definitions;
            }

            for (var i = 0; i < collection.skills.Length; i++)
            {
                var config = collection.skills[i];
                if (config == null || string.IsNullOrWhiteSpace(config.id))
                {
                    warn?.Invoke($"Skill config #{i} missing id, skipped.");
                    continue;
                }

                if (!Enum.TryParse(config.id, true, out SkillId parsedSkillId))
                {
                    warn?.Invoke($"Unknown skill id in config: {config.id}.");
                    continue;
                }

                var displayName = string.IsNullOrWhiteSpace(config.displayName) ? config.id : config.displayName;
                var baseDamage = Mathf.Max(0f, config.baseDamage);
                var cooldown = Mathf.Max(0f, config.cooldown);
                var effects = BuildEffects(config, parsedSkillId, baseDamage, warn);

                definitions.Add(new SkillDefinition(
                    parsedSkillId,
                    displayName,
                    baseDamage,
                    cooldown,
                    effects.ToArray()));
            }

            if (!ContainsSkill(definitions, SkillId.BasicAttack))
            {
                warn?.Invoke("BasicAttack config missing. Using fallback defaults.");
                definitions.Add(CreateDefaultBasicAttackDefinition());
            }

            return definitions;
        }

        private static List<SkillEffectDefinition> BuildEffects(
            SkillConfigEntry config,
            SkillId skillId,
            float legacyBaseDamage,
            Action<string> warn)
        {
            var effects = new List<SkillEffectDefinition>();
            if (config.effects == null || config.effects.Length == 0)
            {
                effects.Add(CreateLegacyDamageEffect(legacyBaseDamage));
                return effects;
            }

            for (var i = 0; i < config.effects.Length; i++)
            {
                var effectConfig = config.effects[i];
                if (effectConfig == null || string.IsNullOrWhiteSpace(effectConfig.type))
                {
                    warn?.Invoke($"Skill {skillId} effect #{i} missing type, skipped.");
                    continue;
                }

                if (!Enum.TryParse(effectConfig.type, true, out SkillEffectType effectType))
                {
                    warn?.Invoke($"Skill {skillId} effect #{i} has unknown type: {effectConfig.type}.");
                    continue;
                }

                var target = SkillEffectTarget.Target;
                if (!string.IsNullOrWhiteSpace(effectConfig.target) &&
                    !Enum.TryParse(effectConfig.target, true, out target))
                {
                    warn?.Invoke($"Skill {skillId} effect #{i} has unknown target: {effectConfig.target}.");
                    continue;
                }

                switch (effectType)
                {
                    case SkillEffectType.Damage:
                    {
                        effects.Add(new SkillEffectDefinition(
                            SkillEffectType.Damage,
                            target,
                            Mathf.Max(0f, effectConfig.baseDamage),
                            default));
                        break;
                    }
                    case SkillEffectType.ApplyBuff:
                    {
                        if (!TryBuildBuff(effectConfig.buff, skillId, i, warn, out var buffDefinition))
                        {
                            continue;
                        }

                        effects.Add(new SkillEffectDefinition(
                            SkillEffectType.ApplyBuff,
                            target,
                            0f,
                            in buffDefinition));
                        break;
                    }
                    default:
                    {
                        warn?.Invoke($"Skill {skillId} effect #{i} unsupported type: {effectType}.");
                        break;
                    }
                }
            }

            if (effects.Count == 0)
            {
                warn?.Invoke($"Skill {skillId} has no valid effects, fallback to legacy damage.");
                effects.Add(CreateLegacyDamageEffect(legacyBaseDamage));
            }

            return effects;
        }

        private static bool TryBuildBuff(
            BuffConfigEntry buffConfig,
            SkillId skillId,
            int effectIndex,
            Action<string> warn,
            out BuffDefinition definition)
        {
            definition = default;
            if (buffConfig == null || string.IsNullOrWhiteSpace(buffConfig.id))
            {
                warn?.Invoke($"Skill {skillId} effect #{effectIndex} missing buff config.");
                return false;
            }

            if (!Enum.TryParse(buffConfig.id, true, out BuffId buffId))
            {
                warn?.Invoke($"Skill {skillId} effect #{effectIndex} has unknown buff id: {buffConfig.id}.");
                return false;
            }

            var duration = Mathf.Max(0f, buffConfig.duration);
            if (duration <= 0f)
            {
                warn?.Invoke($"Skill {skillId} effect #{effectIndex} has invalid buff duration.");
                return false;
            }

            var tickInterval = Mathf.Max(0f, buffConfig.tickInterval);
            var attackBonus = buffConfig.attackBonus;
            var periodicDamage = Mathf.Max(0f, buffConfig.periodicDamage);

            switch (buffId)
            {
                case BuffId.AttackUp:
                    if (Mathf.Approximately(attackBonus, 0f))
                    {
                        warn?.Invoke($"Skill {skillId} effect #{effectIndex} AttackUp requires non-zero attackBonus.");
                        return false;
                    }
                    break;
                case BuffId.BurnDot:
                    if (tickInterval <= 0f || periodicDamage <= 0f)
                    {
                        warn?.Invoke($"Skill {skillId} effect #{effectIndex} BurnDot requires tickInterval > 0 and periodicDamage > 0.");
                        return false;
                    }
                    break;
            }

            definition = new BuffDefinition(buffId, duration, tickInterval, attackBonus, periodicDamage);
            return true;
        }

        private static SkillDefinition CreateDefaultBasicAttackDefinition()
        {
            const float damage = 20f;
            const float cooldown = 0.5f;
            return new SkillDefinition(
                SkillId.BasicAttack,
                "Basic Attack",
                damage,
                cooldown,
                new[] { CreateLegacyDamageEffect(damage) });
        }

        private static SkillEffectDefinition CreateLegacyDamageEffect(float baseDamage)
        {
            return new SkillEffectDefinition(
                SkillEffectType.Damage,
                SkillEffectTarget.Target,
                Mathf.Max(0f, baseDamage),
                default);
        }

        private static bool ContainsSkill(List<SkillDefinition> definitions, SkillId skillId)
        {
            for (var i = 0; i < definitions.Count; i++)
            {
                if (definitions[i].Id == skillId)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
