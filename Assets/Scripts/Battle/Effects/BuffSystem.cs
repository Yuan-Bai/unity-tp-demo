using System;
using System.Collections.Generic;
using BattleFramework.Battle.Combat;
using BattleFramework.Battle.Entities;
using BattleFramework.Battle.Skills;
using UnityEngine;

namespace BattleFramework.Battle.Effects
{
    public sealed class BuffSystem
    {
        private sealed class RuntimeBuffState
        {
            public RuntimeBuffState(UnitEntity source, in BuffDefinition definition, SkillId sourceSkillId)
            {
                Source = source;
                Definition = definition;
                SourceSkillId = sourceSkillId;
                RemainingSeconds = Mathf.Max(0f, definition.DurationSeconds);
                ElapsedSinceLastTick = 0f;
            }

            public UnitEntity Source { get; set; }
            public BuffDefinition Definition { get; set; }
            public SkillId SourceSkillId { get; set; }
            public float RemainingSeconds { get; set; }
            public float ElapsedSinceLastTick { get; set; }
        }

        private readonly CombatResolver _combatResolver;
        private readonly Dictionary<int, Dictionary<BuffId, RuntimeBuffState>> _buffsByUnitId =
            new Dictionary<int, Dictionary<BuffId, RuntimeBuffState>>();

        public BuffSystem(CombatResolver combatResolver)
        {
            _combatResolver = combatResolver ?? throw new ArgumentNullException(nameof(combatResolver));
        }

        public void ApplyOrRefresh(UnitEntity source, UnitEntity target, in BuffDefinition buff, SkillId sourceSkillId)
        {
            if (target == null || !target.IsAlive)
            {
                return;
            }

            if (buff.DurationSeconds <= 0f)
            {
                return;
            }

            if (!_buffsByUnitId.TryGetValue(target.UnitId, out var buffs))
            {
                buffs = new Dictionary<BuffId, RuntimeBuffState>();
                _buffsByUnitId[target.UnitId] = buffs;
            }

            if (buffs.TryGetValue(buff.Id, out var state))
            {
                state.Source = source;
                state.Definition = buff;
                state.SourceSkillId = sourceSkillId;
                state.RemainingSeconds = Mathf.Max(0f, buff.DurationSeconds);
                state.ElapsedSinceLastTick = 0f;
            }
            else
            {
                buffs[buff.Id] = new RuntimeBuffState(source, in buff, sourceSkillId);
            }

            RecalculateAttackModifier(target, buffs);
        }

        public void Tick(UnitEntity target, float deltaTime)
        {
            if (target == null || !_buffsByUnitId.TryGetValue(target.UnitId, out var buffs) || buffs.Count == 0)
            {
                return;
            }

            var safeDeltaTime = Mathf.Max(0f, deltaTime);
            var expired = ListPool<BuffId>.Get();

            foreach (var pair in buffs)
            {
                var state = pair.Value;
                var activeDeltaTime = Mathf.Min(safeDeltaTime, Mathf.Max(0f, state.RemainingSeconds));

                if (state.Definition.Id == BuffId.BurnDot && target.IsAlive)
                {
                    TickDot(target, state, activeDeltaTime);
                }

                state.RemainingSeconds -= safeDeltaTime;

                if (state.RemainingSeconds <= 0f)
                {
                    expired.Add(pair.Key);
                }
            }

            for (var i = 0; i < expired.Count; i++)
            {
                buffs.Remove(expired[i]);
            }

            ListPool<BuffId>.Release(expired);

            if (buffs.Count == 0)
            {
                _buffsByUnitId.Remove(target.UnitId);
                target.SetAttackModifier(0f);
                return;
            }

            RecalculateAttackModifier(target, buffs);
        }

        public float GetAttackBonus(UnitEntity unit)
        {
            if (unit == null || !_buffsByUnitId.TryGetValue(unit.UnitId, out var buffs))
            {
                return 0f;
            }

            var bonus = 0f;
            foreach (var pair in buffs)
            {
                if (pair.Value.Definition.Id == BuffId.AttackUp)
                {
                    bonus += pair.Value.Definition.AttackBonus;
                }
            }

            return bonus;
        }

        public void Clear(UnitEntity target)
        {
            if (target == null)
            {
                return;
            }

            _buffsByUnitId.Remove(target.UnitId);
            target.SetAttackModifier(0f);
        }

        private void TickDot(UnitEntity target, RuntimeBuffState state, float deltaTime)
        {
            var tickInterval = Mathf.Max(0.01f, state.Definition.TickIntervalSeconds);
            var periodicDamage = Mathf.Max(0f, state.Definition.PeriodicDamage);
            if (periodicDamage <= 0f)
            {
                return;
            }

            state.ElapsedSinceLastTick += deltaTime;
            while (state.ElapsedSinceLastTick >= tickInterval && state.RemainingSeconds > 0f)
            {
                state.ElapsedSinceLastTick -= tickInterval;

                var source = state.Source != null ? state.Source : target;
                var dotEffect = new DamageEffect(state.SourceSkillId, periodicDamage);
                _combatResolver.ResolveDamage(source, target, in dotEffect);
            }
        }

        private static void RecalculateAttackModifier(UnitEntity target, Dictionary<BuffId, RuntimeBuffState> buffs)
        {
            var attackBonus = 0f;
            foreach (var pair in buffs)
            {
                var buffState = pair.Value;
                if (buffState.Definition.Id == BuffId.AttackUp)
                {
                    attackBonus += buffState.Definition.AttackBonus;
                }
            }

            target.SetAttackModifier(attackBonus);
        }

        private static class ListPool<T>
        {
            private static readonly Stack<List<T>> Pool = new Stack<List<T>>();

            public static List<T> Get()
            {
                if (Pool.Count > 0)
                {
                    var list = Pool.Pop();
                    list.Clear();
                    return list;
                }

                return new List<T>();
            }

            public static void Release(List<T> list)
            {
                list.Clear();
                Pool.Push(list);
            }
        }
    }
}
