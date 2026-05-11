using System;
using BattleFramework.Battle.Entities;
using BattleFramework.Battle.Events;
using BattleFramework.Battle.Triggers;
using BattleFramework.Core.Events;

namespace BattleFramework.Battle.Skills
{
    public sealed class SkillExecutor
    {
        private readonly IEventBus _eventBus;
        private readonly TriggerSystem _triggerSystem;

        public SkillExecutor(IEventBus eventBus, TriggerSystem triggerSystem)
        {
            _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            _triggerSystem = triggerSystem ?? throw new ArgumentNullException(nameof(triggerSystem));
        }

        public int Execute(UnitEntity caster, UnitEntity target, in SkillDefinition definition)
        {
            var requestEvent = new SkillCastRequestEvent(caster.UnitId, target.UnitId, definition.Id);
            _eventBus.Publish(in requestEvent);

            var damage = _triggerSystem.ProcessSkillCast(caster, target, in definition);

            var resolvedEvent = new SkillCastResolvedEvent(caster.UnitId, target.UnitId, definition.Id, damage);
            _eventBus.Publish(in resolvedEvent);
            return damage;
        }
    }
}
