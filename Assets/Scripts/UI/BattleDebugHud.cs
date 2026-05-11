using BattleFramework.Battle.Entities;
using BattleFramework.Battle.Events;
using BattleFramework.Battle.Skills;
using BattleFramework.Core.Events;
using UnityEngine;

namespace BattleFramework.UI
{
    public sealed class BattleDebugHud : MonoBehaviour
    {
        private UnitEntity _attacker;
        private UnitEntity _defender;
        private IEventBus _eventBus;
        private bool _isSubscribed;

        private string _lastEvent = "None";
        private int _lastDamage;

        public void Initialize(UnitEntity attacker, UnitEntity defender, IEventBus eventBus)
        {
            UnsubscribeIfNeeded();

            _attacker = attacker;
            _defender = defender;
            _eventBus = eventBus;

            SubscribeIfNeeded();
        }

        private void OnDestroy()
        {
            UnsubscribeIfNeeded();
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(16f, 16f, 420f, 260f), GUI.skin.box);
            GUILayout.Label("BattleFramework-X Week2 Debug HUD");
            GUILayout.Label("Input: WASD Move, Mouse Look, Wheel Zoom, Space Cast Cycle, R Reset");
            GUILayout.Space(8f);

            if (_attacker != null)
            {
                GUILayout.Label($"Attacker HP: {_attacker.CurrentHp}/{_attacker.MaxHp}");
                GUILayout.Label($"Attacker State: {_attacker.CurrentState}");
                GUILayout.Label($"Attacker ATK: {_attacker.Attack}+{_attacker.AttackModifier:0.0}");
                GUILayout.Label($"BasicAttack CD: {_attacker.SkillComponent?.GetRemainingCooldown(SkillId.BasicAttack):0.00}s");
                GUILayout.Label($"Rally CD: {_attacker.SkillComponent?.GetRemainingCooldown(SkillId.Rally):0.00}s");
                GUILayout.Label($"Ignite CD: {_attacker.SkillComponent?.GetRemainingCooldown(SkillId.Ignite):0.00}s");
            }

            if (_defender != null)
            {
                GUILayout.Label($"Defender HP: {_defender.CurrentHp}/{_defender.MaxHp}");
                GUILayout.Label($"Defender State: {_defender.CurrentState}");
                GUILayout.Label($"Defender ATK: {_defender.Attack}+{_defender.AttackModifier:0.0}");
            }

            GUILayout.Space(8f);
            GUILayout.Label($"Last Damage: {_lastDamage}");
            GUILayout.Label($"Last Event: {_lastEvent}");
            GUILayout.EndArea();
        }

        private void SubscribeIfNeeded()
        {
            if (_isSubscribed || _eventBus == null)
            {
                return;
            }

            _eventBus.Subscribe<SkillCastRequestEvent>(OnSkillCastRequest);
            _eventBus.Subscribe<SkillCastResolvedEvent>(OnSkillCastResolved);
            _eventBus.Subscribe<UnitDamagedEvent>(OnUnitDamaged);
            _eventBus.Subscribe<UnitDiedEvent>(OnUnitDied);
            _isSubscribed = true;
        }

        private void UnsubscribeIfNeeded()
        {
            if (!_isSubscribed || _eventBus == null)
            {
                return;
            }

            _eventBus.Unsubscribe<SkillCastRequestEvent>(OnSkillCastRequest);
            _eventBus.Unsubscribe<SkillCastResolvedEvent>(OnSkillCastResolved);
            _eventBus.Unsubscribe<UnitDamagedEvent>(OnUnitDamaged);
            _eventBus.Unsubscribe<UnitDiedEvent>(OnUnitDied);
            _isSubscribed = false;
        }

        private void OnSkillCastRequest(SkillCastRequestEvent gameEvent)
        {
            _lastEvent = $"CastRequest Caster:{gameEvent.CasterId} Target:{gameEvent.TargetId} Skill:{gameEvent.SkillId}";
        }

        private void OnSkillCastResolved(SkillCastResolvedEvent gameEvent)
        {
            _lastEvent = $"CastResolved Damage:{gameEvent.Damage}";
            _lastDamage = gameEvent.Damage;
        }

        private void OnUnitDamaged(UnitDamagedEvent gameEvent)
        {
            _lastEvent = $"UnitDamaged {gameEvent.SourceUnitId}->{gameEvent.TargetUnitId} : {gameEvent.Damage}";
            _lastDamage = gameEvent.Damage;
        }

        private void OnUnitDied(UnitDiedEvent gameEvent)
        {
            _lastEvent = $"UnitDied Unit:{gameEvent.UnitId}";
        }
    }
}
