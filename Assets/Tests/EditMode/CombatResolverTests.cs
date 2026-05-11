using BattleFramework.Battle.Combat;
using BattleFramework.Battle.Effects;
using BattleFramework.Battle.Entities;
using BattleFramework.Battle.Events;
using BattleFramework.Battle.Skills;
using BattleFramework.Battle.States;
using BattleFramework.Core.Events;
using NUnit.Framework;

namespace BattleFramework.Tests.EditMode
{
    public sealed class CombatResolverTests
    {
        [Test]
        public void ResolveDamage_AppliesDeterministicFormula_AndPublishesEvents()
        {
            var eventBus = new EventBus();
            var resolver = new CombatResolver(eventBus);
            var source = new UnitEntity(1, "Source", UnitFaction.Friendly, 100, 15, 2);
            var target = new UnitEntity(2, "Target", UnitFaction.Hostile, 100, 8, 5);
            var effect = new DamageEffect(SkillId.BasicAttack, 20f);

            var damagedRaised = false;
            var hpChangedRaised = false;
            eventBus.Subscribe<UnitDamagedEvent>(_ => damagedRaised = true);
            eventBus.Subscribe<UnitHpChangedEvent>(_ => hpChangedRaised = true);

            var damage = resolver.ResolveDamage(source, target, in effect);

            Assert.AreEqual(30, damage);
            Assert.AreEqual(70, target.CurrentHp);
            Assert.IsTrue(damagedRaised);
            Assert.IsTrue(hpChangedRaised);
        }

        [Test]
        public void ResolveDamage_KillTarget_PublishesDeathEventAndSwitchesState()
        {
            var eventBus = new EventBus();
            var resolver = new CombatResolver(eventBus);
            var source = new UnitEntity(1, "Source", UnitFaction.Friendly, 100, 50, 0);
            var target = new UnitEntity(2, "Target", UnitFaction.Hostile, 30, 8, 0);
            var effect = new DamageEffect(SkillId.BasicAttack, 10f);

            var deathRaised = false;
            eventBus.Subscribe<UnitDiedEvent>(_ => deathRaised = true);

            var damage = resolver.ResolveDamage(source, target, in effect);

            Assert.AreEqual(30, damage);
            Assert.AreEqual(0, target.CurrentHp);
            Assert.AreEqual(UnitState.Dead, target.CurrentState);
            Assert.IsTrue(deathRaised);
        }

        [Test]
        public void ResolveDamage_UsesEffectiveAttack_WhenAttackBuffIsActive()
        {
            var eventBus = new EventBus();
            var resolver = new CombatResolver(eventBus);
            var source = new UnitEntity(1, "Source", UnitFaction.Friendly, 100, 10, 2);
            var target = new UnitEntity(2, "Target", UnitFaction.Hostile, 100, 8, 5);
            source.SetAttackModifier(8f);

            var effect = new DamageEffect(SkillId.BasicAttack, 12f);
            var damage = resolver.ResolveDamage(source, target, in effect);

            // 12 + (10 + 8) - 5 = 25
            Assert.AreEqual(25, damage);
            Assert.AreEqual(75, target.CurrentHp);
        }
    }
}
