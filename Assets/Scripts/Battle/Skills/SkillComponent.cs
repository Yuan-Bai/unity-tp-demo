using System;
using System.Collections.Generic;
using BattleFramework.Battle.Entities;
using UnityEngine;

namespace BattleFramework.Battle.Skills
{
    public sealed class SkillComponent
    {
        private readonly UnitEntity _owner;
        private readonly ISkillDefinitionRepository _definitionRepository;
        private readonly SkillExecutor _skillExecutor;
        private readonly Dictionary<SkillId, float> _nextAvailableCastTimeBySkill =
            new Dictionary<SkillId, float>();

        private float _elapsedTimeSeconds;

        public SkillComponent(UnitEntity owner, ISkillDefinitionRepository definitionRepository, SkillExecutor skillExecutor)
        {
            _owner = owner ?? throw new ArgumentNullException(nameof(owner));
            _definitionRepository = definitionRepository ?? throw new ArgumentNullException(nameof(definitionRepository));
            _skillExecutor = skillExecutor ?? throw new ArgumentNullException(nameof(skillExecutor));
        }

        public void Tick(float deltaTime)
        {
            _elapsedTimeSeconds += Mathf.Max(0f, deltaTime);
        }

        public bool TryCast(SkillId skillId, UnitEntity target)
        {
            return TryCast(skillId, target, out _);
        }

        public bool TryCast(SkillId skillId, UnitEntity target, out int damage)
        {
            damage = 0;

            if (!_owner.IsAlive || target == null || !target.IsAlive)
            {
                return false;
            }

            if (!_definitionRepository.TryGet(skillId, out var definition))
            {
                return false;
            }

            if (_nextAvailableCastTimeBySkill.TryGetValue(skillId, out var nextReadyTime) &&
                _elapsedTimeSeconds < nextReadyTime)
            {
                return false;
            }

            _owner.EnterCastState();
            damage = _skillExecutor.Execute(_owner, target, in definition);
            _owner.EnterIdleState();

            var cooldown = Mathf.Max(0f, definition.CooldownSeconds);
            _nextAvailableCastTimeBySkill[skillId] = _elapsedTimeSeconds + cooldown;
            return true;
        }

        public float GetRemainingCooldown(SkillId skillId)
        {
            if (_nextAvailableCastTimeBySkill.TryGetValue(skillId, out var nextReadyTime))
            {
                return Mathf.Max(0f, nextReadyTime - _elapsedTimeSeconds);
            }

            return 0f;
        }

        public void ResetCooldowns()
        {
            _elapsedTimeSeconds = 0f;
            _nextAvailableCastTimeBySkill.Clear();
        }
    }
}
