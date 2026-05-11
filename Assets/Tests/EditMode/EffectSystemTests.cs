using BattleFramework.Battle.Combat;
using BattleFramework.Battle.Effects;
using BattleFramework.Battle.Entities;
using BattleFramework.Battle.Skills;
using BattleFramework.Core.Events;
using NUnit.Framework;

namespace BattleFramework.Tests.EditMode
{
    public sealed class EffectSystemTests
    {
        [Test]
        public void ApplySkillEffects_MixedEffects_RespectsOrderAndDamageSum()
        {
            var eventBus = new EventBus();
            var resolver = new CombatResolver(eventBus);
            var buffSystem = new BuffSystem(resolver);
            var effectSystem = new EffectSystem(resolver, buffSystem);

            var caster = new UnitEntity(1, "Caster", UnitFaction.Friendly, 100, 10, 2);
            var target = new UnitEntity(2, "Target", UnitFaction.Hostile, 100, 8, 5);
            var attackUp = new BuffDefinition(BuffId.AttackUp, 5f, 0f, 8f, 0f);

            var definition = new SkillDefinition(
                SkillId.Rally,
                "RallyStrike",
                0f,
                1f,
                new[]
                {
                    new SkillEffectDefinition(SkillEffectType.ApplyBuff, SkillEffectTarget.Caster, 0f, in attackUp),
                    new SkillEffectDefinition(SkillEffectType.Damage, SkillEffectTarget.Target, 20f, default)
                });

            var damage = effectSystem.ApplySkillEffects(caster, target, in definition);

            // 20 + (10 + 8) - 5 = 33
            Assert.AreEqual(33, damage);
            Assert.AreEqual(67, target.CurrentHp);
            Assert.AreEqual(8f, caster.AttackModifier, 0.001f);
        }

        [Test]
        public void ApplySkillEffects_MultipleDamageEffects_ReturnsAccumulatedDamage()
        {
            var eventBus = new EventBus();
            var resolver = new CombatResolver(eventBus);
            var buffSystem = new BuffSystem(resolver);
            var effectSystem = new EffectSystem(resolver, buffSystem);

            var caster = new UnitEntity(1, "Caster", UnitFaction.Friendly, 100, 10, 0);
            var target = new UnitEntity(2, "Target", UnitFaction.Hostile, 100, 8, 5);

            var definition = new SkillDefinition(
                SkillId.BasicAttack,
                "DoubleHit",
                0f,
                0.5f,
                new[]
                {
                    new SkillEffectDefinition(SkillEffectType.Damage, SkillEffectTarget.Target, 5f, default),
                    new SkillEffectDefinition(SkillEffectType.Damage, SkillEffectTarget.Target, 10f, default)
                });

            var damage = effectSystem.ApplySkillEffects(caster, target, in definition);

            Assert.AreEqual(25, damage);
            Assert.AreEqual(75, target.CurrentHp);
        }
    }
}
