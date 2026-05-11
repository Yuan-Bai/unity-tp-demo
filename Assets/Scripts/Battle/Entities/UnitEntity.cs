using BattleFramework.Battle.Skills;
using BattleFramework.Battle.States;
using BattleFramework.Core.FSM;
using UnityEngine;

namespace BattleFramework.Battle.Entities
{
    public sealed class UnitEntity
    {
        public UnitEntity(int unitId, string displayName, UnitFaction faction, int maxHp, int attack, int defense)
        {
            UnitId = unitId;
            DisplayName = displayName;
            Faction = faction;
            MaxHp = Mathf.Max(1, maxHp);
            Attack = Mathf.Max(0, attack);
            Defense = Mathf.Max(0, defense);
            CurrentHp = MaxHp;

            StateMachine = new StateMachine<UnitState>();
            StateMachine.AddState(new SimpleUnitState(UnitState.Idle));
            StateMachine.AddState(new SimpleUnitState(UnitState.Move));
            StateMachine.AddState(new SimpleUnitState(UnitState.Cast));
            StateMachine.AddState(new SimpleUnitState(UnitState.Dead));
            StateMachine.ChangeState(UnitState.Idle);
        }

        public int UnitId { get; }
        public string DisplayName { get; }
        public UnitFaction Faction { get; }
        public int MaxHp { get; }
        public int Attack { get; }
        public int Defense { get; }

        public int CurrentHp { get; private set; }
        public bool IsAlive => CurrentHp > 0;
        public float AttackModifier { get; private set; }
        public float EffectiveAttack => Attack + AttackModifier;
        public StateMachine<UnitState> StateMachine { get; }
        public UnitState CurrentState => StateMachine.CurrentStateId;
        public SkillComponent SkillComponent { get; private set; }

        public void AttachSkillComponent(SkillComponent skillComponent)
        {
            SkillComponent = skillComponent;
        }

        public void Tick(float deltaTime)
        {
            StateMachine.Tick(deltaTime);
            SkillComponent?.Tick(deltaTime);
        }

        public void EnterCastState()
        {
            if (IsAlive)
            {
                StateMachine.ChangeState(UnitState.Cast);
            }
        }

        public void EnterIdleState()
        {
            if (IsAlive)
            {
                StateMachine.ChangeState(UnitState.Idle);
            }
        }

        public int ApplyDamage(int incomingDamage)
        {
            if (!IsAlive)
            {
                return 0;
            }

            var clampedDamage = Mathf.Max(0, incomingDamage);
            var previousHp = CurrentHp;
            CurrentHp = Mathf.Max(0, CurrentHp - clampedDamage);
            if (CurrentHp == 0)
            {
                StateMachine.ChangeState(UnitState.Dead);
            }

            return previousHp - CurrentHp;
        }

        public void SetAttackModifier(float attackModifier)
        {
            AttackModifier = attackModifier;
        }

        public void ResetForBattle()
        {
            CurrentHp = MaxHp;
            AttackModifier = 0f;
            StateMachine.ChangeState(UnitState.Idle);
            SkillComponent?.ResetCooldowns();
        }
    }
}
