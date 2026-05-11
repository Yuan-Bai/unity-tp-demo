using BattleFramework.Battle.Combat;
using BattleFramework.Battle.Effects;
using BattleFramework.Battle.Entities;
using BattleFramework.Battle.Skills;
using BattleFramework.Core.Events;
using NUnit.Framework;

namespace BattleFramework.Tests.EditMode
{
    public sealed class BuffSystemTests
    {
        [Test]
        public void AttackUp_ApplyAndExpire_ModifiesAttackBonus()
        {
            var eventBus = new EventBus();
            var resolver = new CombatResolver(eventBus);
            var buffSystem = new BuffSystem(resolver);
            var source = new UnitEntity(1, "Source", UnitFaction.Friendly, 100, 10, 2);
            var target = new UnitEntity(2, "Target", UnitFaction.Friendly, 100, 10, 2);
            var buff = new BuffDefinition(BuffId.AttackUp, 2f, 0f, 8f, 0f);

            buffSystem.ApplyOrRefresh(source, target, in buff, SkillId.Rally);
            Assert.AreEqual(8f, target.AttackModifier, 0.001f);
            Assert.AreEqual(8f, buffSystem.GetAttackBonus(target), 0.001f);

            buffSystem.Tick(target, 1f);
            Assert.AreEqual(8f, target.AttackModifier, 0.001f);

            buffSystem.Tick(target, 1.1f);
            Assert.AreEqual(0f, target.AttackModifier, 0.001f);
            Assert.AreEqual(0f, buffSystem.GetAttackBonus(target), 0.001f);
        }

        [Test]
        public void BurnDot_TicksPeriodically_AndStopsAfterDuration()
        {
            var eventBus = new EventBus();
            var resolver = new CombatResolver(eventBus);
            var buffSystem = new BuffSystem(resolver);
            var source = new UnitEntity(1, "Source", UnitFaction.Friendly, 100, 0, 0);
            var target = new UnitEntity(2, "Target", UnitFaction.Hostile, 100, 0, 0);
            var burn = new BuffDefinition(BuffId.BurnDot, 3.2f, 1f, 0f, 5f);

            buffSystem.ApplyOrRefresh(source, target, in burn, SkillId.Ignite);

            buffSystem.Tick(target, 1f);
            buffSystem.Tick(target, 1f);
            buffSystem.Tick(target, 1f);
            buffSystem.Tick(target, 1f);

            Assert.AreEqual(85, target.CurrentHp);
        }

        [Test]
        public void ReapplySameBuff_RefreshesDuration_WithoutStacking()
        {
            var eventBus = new EventBus();
            var resolver = new CombatResolver(eventBus);
            var buffSystem = new BuffSystem(resolver);
            var source = new UnitEntity(1, "Source", UnitFaction.Friendly, 100, 10, 2);
            var target = new UnitEntity(2, "Target", UnitFaction.Friendly, 100, 10, 2);
            var buff = new BuffDefinition(BuffId.AttackUp, 2f, 0f, 8f, 0f);

            buffSystem.ApplyOrRefresh(source, target, in buff, SkillId.Rally);
            buffSystem.Tick(target, 1f);
            buffSystem.ApplyOrRefresh(source, target, in buff, SkillId.Rally);

            Assert.AreEqual(8f, target.AttackModifier, 0.001f);

            buffSystem.Tick(target, 1.5f);
            Assert.AreEqual(8f, target.AttackModifier, 0.001f);

            buffSystem.Tick(target, 0.6f);
            Assert.AreEqual(0f, target.AttackModifier, 0.001f);
        }
    }
}
