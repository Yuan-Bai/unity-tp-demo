using System.Collections.Generic;
using BattleFramework.Battle.Effects;
using BattleFramework.Battle.Skills;
using BattleFramework.Data.Config;
using NUnit.Framework;
using UnityEngine;

namespace BattleFramework.Tests.EditMode
{
    public sealed class SkillConfigLoaderTests
    {
        private sealed class FakeConfigLoader : IConfigLoader
        {
            private readonly TextAsset _textAsset;

            public FakeConfigLoader(string json)
            {
                _textAsset = new TextAsset(json);
            }

            public TextAsset LoadTextAsset(string assetPath)
            {
                return _textAsset;
            }
        }

        [Test]
        public void Load_LegacyJson_StillBuildsDamageEffect()
        {
            const string json = "{\"skills\":[{\"id\":\"BasicAttack\",\"displayName\":\"Basic Attack\",\"baseDamage\":20.0,\"cooldown\":0.5}]}";
            var loader = new SkillConfigLoader(new FakeConfigLoader(json));

            var config = loader.Load("mock");
            var definitions = SkillDefinitionMapper.BuildDefinitions(config);
            var basicAttack = GetById(definitions, SkillId.BasicAttack);

            Assert.AreEqual(1, basicAttack.Effects.Length);
            Assert.AreEqual(SkillEffectType.Damage, basicAttack.Effects[0].EffectType);
            Assert.AreEqual(20f, basicAttack.Effects[0].BaseDamage, 0.001f);
        }

        [Test]
        public void Load_NewJson_ParsesBuffEffects()
        {
            const string json =
                "{\"skills\":[" +
                "{\"id\":\"BasicAttack\",\"displayName\":\"Basic Attack\",\"baseDamage\":20.0,\"cooldown\":0.5}," +
                "{\"id\":\"Rally\",\"displayName\":\"Rally\",\"cooldown\":3.0,\"effects\":[" +
                "{\"type\":\"ApplyBuff\",\"target\":\"Caster\",\"buff\":{\"id\":\"AttackUp\",\"duration\":5.0,\"attackBonus\":8.0}}" +
                "]}" +
                "]}";

            var loader = new SkillConfigLoader(new FakeConfigLoader(json));
            var config = loader.Load("mock");
            var definitions = SkillDefinitionMapper.BuildDefinitions(config);
            var rally = GetById(definitions, SkillId.Rally);

            Assert.AreEqual(1, rally.Effects.Length);
            Assert.AreEqual(SkillEffectType.ApplyBuff, rally.Effects[0].EffectType);
            Assert.AreEqual(BuffId.AttackUp, rally.Effects[0].BuffDefinition.Id);
            Assert.AreEqual(8f, rally.Effects[0].BuffDefinition.AttackBonus, 0.001f);
        }

        [Test]
        public void Load_InvalidEffectEntry_DoesNotBreakWholeCollection()
        {
            const string json =
                "{\"skills\":[" +
                "{\"id\":\"BasicAttack\",\"displayName\":\"Basic Attack\",\"baseDamage\":20.0,\"cooldown\":0.5}," +
                "{\"id\":\"Ignite\",\"displayName\":\"Ignite\",\"cooldown\":4.0,\"effects\":[" +
                "{\"type\":\"InvalidType\"}," +
                "{\"type\":\"ApplyBuff\",\"target\":\"Target\",\"buff\":{\"id\":\"BurnDot\",\"duration\":4.0,\"tickInterval\":1.0,\"periodicDamage\":6.0}}" +
                "]}" +
                "]}";

            var warnings = new List<string>();
            var loader = new SkillConfigLoader(new FakeConfigLoader(json));

            var config = loader.Load("mock");
            var definitions = SkillDefinitionMapper.BuildDefinitions(config, warnings.Add);
            var ignite = GetById(definitions, SkillId.Ignite);

            Assert.AreEqual(1, ignite.Effects.Length);
            Assert.AreEqual(SkillEffectType.ApplyBuff, ignite.Effects[0].EffectType);
            Assert.AreEqual(BuffId.BurnDot, ignite.Effects[0].BuffDefinition.Id);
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
