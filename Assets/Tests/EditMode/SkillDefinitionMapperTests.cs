using System.Collections.Generic;
using BattleFramework.Battle.Effects;
using BattleFramework.Battle.Skills;
using BattleFramework.Data.Config;
using NUnit.Framework;

namespace BattleFramework.Tests.EditMode
{
    public sealed class SkillDefinitionMapperTests
    {
        [Test]
        public void BuildDefinitions_LegacySkillConfig_UsesDamageFallbackEffect()
        {
            var collection = new SkillConfigCollection
            {
                skills = new[]
                {
                    new SkillConfigEntry
                    {
                        id = "BasicAttack",
                        displayName = "Basic Attack",
                        baseDamage = 20f,
                        cooldown = 0.5f,
                        effects = new SkillEffectConfigEntry[0]
                    }
                }
            };

            var definitions = SkillDefinitionMapper.BuildDefinitions(collection);
            var basicAttack = GetById(definitions, SkillId.BasicAttack);

            Assert.AreEqual(1, basicAttack.Effects.Length);
            Assert.AreEqual(SkillEffectType.Damage, basicAttack.Effects[0].EffectType);
            Assert.AreEqual(SkillEffectTarget.Target, basicAttack.Effects[0].Target);
            Assert.AreEqual(20f, basicAttack.Effects[0].BaseDamage, 0.001f);
        }

        [Test]
        public void BuildDefinitions_NewEffectsConfig_MapsBuffAndDamageEffects()
        {
            var collection = new SkillConfigCollection
            {
                skills = new[]
                {
                    new SkillConfigEntry
                    {
                        id = "BasicAttack",
                        displayName = "Basic Attack",
                        baseDamage = 20f,
                        cooldown = 0.5f
                    },
                    new SkillConfigEntry
                    {
                        id = "Ignite",
                        displayName = "Ignite",
                        cooldown = 4f,
                        effects = new[]
                        {
                            new SkillEffectConfigEntry
                            {
                                type = "ApplyBuff",
                                target = "Target",
                                buff = new BuffConfigEntry
                                {
                                    id = "BurnDot",
                                    duration = 4f,
                                    tickInterval = 1f,
                                    periodicDamage = 8f
                                }
                            },
                            new SkillEffectConfigEntry
                            {
                                type = "Damage",
                                target = "Target",
                                baseDamage = 5f
                            }
                        }
                    }
                }
            };

            var definitions = SkillDefinitionMapper.BuildDefinitions(collection);
            var ignite = GetById(definitions, SkillId.Ignite);

            Assert.AreEqual(2, ignite.Effects.Length);
            Assert.AreEqual(SkillEffectType.ApplyBuff, ignite.Effects[0].EffectType);
            Assert.AreEqual(BuffId.BurnDot, ignite.Effects[0].BuffDefinition.Id);
            Assert.AreEqual(SkillEffectType.Damage, ignite.Effects[1].EffectType);
            Assert.AreEqual(5f, ignite.Effects[1].BaseDamage, 0.001f);
        }

        [Test]
        public void BuildDefinitions_InvalidEffectConfig_SkipsInvalidEntriesAndContinues()
        {
            var warnings = new List<string>();
            var collection = new SkillConfigCollection
            {
                skills = new[]
                {
                    new SkillConfigEntry
                    {
                        id = "BasicAttack",
                        displayName = "Basic Attack",
                        baseDamage = 20f,
                        cooldown = 0.5f
                    },
                    new SkillConfigEntry
                    {
                        id = "Rally",
                        displayName = "Rally",
                        cooldown = 2f,
                        effects = new[]
                        {
                            new SkillEffectConfigEntry
                            {
                                type = "InvalidType"
                            },
                            new SkillEffectConfigEntry
                            {
                                type = "ApplyBuff",
                                target = "Caster",
                                buff = new BuffConfigEntry
                                {
                                    id = "AttackUp",
                                    duration = 5f,
                                    attackBonus = 8f
                                }
                            }
                        }
                    }
                }
            };

            var definitions = SkillDefinitionMapper.BuildDefinitions(collection, warnings.Add);
            var rally = GetById(definitions, SkillId.Rally);

            Assert.AreEqual(1, rally.Effects.Length);
            Assert.AreEqual(SkillEffectType.ApplyBuff, rally.Effects[0].EffectType);
            Assert.AreEqual(BuffId.AttackUp, rally.Effects[0].BuffDefinition.Id);
            Assert.IsTrue(warnings.Count > 0);
        }

        private static SkillDefinition GetById(List<SkillDefinition> definitions, SkillId skillId)
        {
            for (var i = 0; i < definitions.Count; i++)
            {
                if (definitions[i].Id == skillId)
                {
                    return definitions[i];
                }
            }

            throw new AssertionException($"Skill definition not found: {skillId}");
        }
    }
}
