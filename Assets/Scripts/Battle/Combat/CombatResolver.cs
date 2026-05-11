using System;
using BattleFramework.Battle.Effects;
using BattleFramework.Battle.Entities;
using BattleFramework.Battle.Events;
using BattleFramework.Core.Events;
using UnityEngine;

namespace BattleFramework.Battle.Combat
{
    public sealed class CombatResolver
    {
        private readonly IEventBus _eventBus;

        public CombatResolver(IEventBus eventBus)
        {
            _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        }

        public int ResolveDamage(UnitEntity source, UnitEntity target, in DamageEffect effect)
        {
            if (source == null || target == null || !source.IsAlive || !target.IsAlive)
            {
                return 0;
            }

            var rawDamage = effect.BaseDamage + source.EffectiveAttack - target.Defense;
            var finalDamage = Mathf.Max(1, Mathf.RoundToInt(rawDamage));
            finalDamage = target.ApplyDamage(finalDamage);

            var damagedEvent = new UnitDamagedEvent(source.UnitId, target.UnitId, effect.SkillId, finalDamage);
            _eventBus.Publish(in damagedEvent);

            var hpChangedEvent = new UnitHpChangedEvent(target.UnitId, target.CurrentHp, target.MaxHp);
            _eventBus.Publish(in hpChangedEvent);

            if (!target.IsAlive)
            {
                var diedEvent = new UnitDiedEvent(target.UnitId);
                _eventBus.Publish(in diedEvent);
            }

            return finalDamage;
        }
    }
}
