using System;
using BattleFramework.Battle.Combat;
using BattleFramework.Battle.Entities;
using BattleFramework.Battle.Effects;
using BattleFramework.Battle.Events;
using BattleFramework.Battle.Skills;
using BattleFramework.Battle.Triggers;
using BattleFramework.Battle.Views;
using BattleFramework.Core.Events;
using BattleFramework.Core.Input;
using BattleFramework.Core.Logging;
using BattleFramework.Core.Services;
using BattleFramework.Data.Config;
using BattleFramework.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using CoreLogger = BattleFramework.Core.Logging.ILogger;
using Cinemachine;

namespace BattleFramework.App
{
    public sealed class BattleBootstrapMono : MonoBehaviour
    {
        private const string SkillConfigAssetPath = "Assets/Configs/skills_week1.json";
        private const string PlayerRootName = "QianXiao";
        private const string EnemyRootName = "EnemyRoot";

        private IEventBus _eventBus;
        private CoreLogger _logger;
        private IPlayerInputReader _inputReader;
        private PlayerInput _playerInput;
        private UnitEntity _attacker;
        private UnitEntity _defender;
        private UnitViewMono _attackerView;
        private UnitViewMono _defenderView;
        private BuffSystem _buffSystem;
        private readonly SkillId[] _castSkillCycle = { SkillId.BasicAttack, SkillId.Rally, SkillId.Ignite };
        private int _nextCastSkillIndex;
        private bool _animationEventsBound;
        private bool _castRequested;
        private bool _resetRequested;

        private void Awake()
        {
            InitializeServices();
            InitializeInput();
            InitializeBattleWorld();
            InitializeCameraController();
            InitializeDebugHud();
            InitializePlayer();
            SubscribeAnimationEvents();

            _logger.Info(LogCategory.Core, "Week2 vertical slice initialized. Controls: WASD move, Mouse look, Wheel zoom, Space cast cycle (BasicAttack->Rally->Ignite), R reset.");
        }

        private void OnDestroy()
        {
            if (_playerInput != null)
            {
                _playerInput.CastPerformed -= OnCastPerformed;
                _playerInput.ResetPerformed -= OnResetPerformed;
            }
            UnsubscribeAnimationEvents();
            ServiceLocator.Clear();
        }

        private void Update()
        {
            if (_attacker == null || _defender == null)
            {
                return;
            }

            var deltaTime = Time.deltaTime;
            _attacker.Tick(deltaTime);
            _defender.Tick(deltaTime);
            _buffSystem?.Tick(_attacker, deltaTime);
            _buffSystem?.Tick(_defender, deltaTime);

            if (_castRequested)
            {
                _castRequested = false;
                var skillId = GetNextCastSkillId();
                if (_attacker.SkillComponent.TryCast(skillId, _defender, out var damage))
                {
                    _logger.Info(LogCategory.Battle, $"{skillId} resolved with {damage} damage.");
                }
                else
                {
                    _logger.Warn(LogCategory.Battle, $"{skillId} cast request ignored (cooldown/invalid target/dead unit).");
                }
            }

            if (_resetRequested)
            {
                _resetRequested = false;
                ResetBattle();
            }
        }

        private void InitializeServices()
        {
            ServiceLocator.Clear();

            _eventBus = new EventBus();
            _logger = new UnityLogger();
            var configLoader = new UnityTextAssetConfigLoader();

            ServiceLocator.Register<IEventBus>(_eventBus);
            ServiceLocator.Register<CoreLogger>(_logger);
            ServiceLocator.Register<IConfigLoader>(configLoader);
        }

        private void InitializeInput()
        {
            var inputProvider = UnityEngine.Object.FindAnyObjectByType<PlayerInput>();
            if (inputProvider == null)
            {
                var inputObject = new GameObject(nameof(PlayerInput));
                inputProvider = inputObject.AddComponent<PlayerInput>();
            }

            _playerInput = inputProvider;
            _playerInput.CastPerformed += OnCastPerformed;
            _playerInput.ResetPerformed += OnResetPerformed;

            _inputReader = _playerInput;
            ServiceLocator.Register<IPlayerInputReader>(_inputReader);
            _logger.Info(LogCategory.Core, "Input reader: PlayerInputActions bridge");
        }

        private void InitializeCameraController()
        {
            var vcam = FindAnyObjectByType<CinemachineVirtualCamera>();
            if (vcam == null)
            {
                _logger.Warn(LogCategory.Core, "Camera controller initialization skipped: no CinemachineVirtualCamera found.");
                return;
            }

            var camcontroller = vcam.GetComponent<CameraController>();
            if (camcontroller == null)
            {
                camcontroller = vcam.gameObject.AddComponent<CameraController>();
            }

            camcontroller.InitializeInput(_inputReader);
        }

        private void InitializeBattleWorld()
        {
            var skillConfigCollection = new SkillConfigLoader(ServiceLocator.Resolve<IConfigLoader>()).Load(SkillConfigAssetPath);
            var skillDefinitions = SkillDefinitionMapper.BuildDefinitions(
                skillConfigCollection,
                warning => _logger.Warn(LogCategory.Data, warning));
            var skillRepository = new InMemorySkillDefinitionRepository(skillDefinitions);

            var combatResolver = new CombatResolver(_eventBus);
            _buffSystem = new BuffSystem(combatResolver);
            var effectSystem = new EffectSystem(combatResolver, _buffSystem);
            var triggerSystem = new TriggerSystem(effectSystem);
            var skillExecutor = new SkillExecutor(_eventBus, triggerSystem);

            _attacker = CreateUnitEntity(
                unitId: 1,
                displayName: "Attacker",
                faction: UnitFaction.Friendly,
                maxHp: 120,
                attack: 18,
                defense: 4,
                skillRepository: skillRepository,
                skillExecutor: skillExecutor);

            _defender = CreateUnitEntity(
                unitId: 2,
                displayName: "Defender",
                faction: UnitFaction.Hostile,
                maxHp: 140,
                attack: 12,
                defense: 6,
                skillRepository: skillRepository,
                skillExecutor: skillExecutor);

            BindAttackerView();
            BindDefenderView();

            PublishHpChanged(_attacker);
            PublishHpChanged(_defender);
        }

        private void InitializeDebugHud()
        {
            var hudObject = GameObject.Find(nameof(BattleDebugHud));
            if (hudObject == null)
            {
                hudObject = new GameObject(nameof(BattleDebugHud));
            }

            var hud = hudObject.GetComponent<BattleDebugHud>();
            if (hud == null)
            {
                hud = hudObject.AddComponent<BattleDebugHud>();
            }

            hud.Initialize(_attacker, _defender, _eventBus);
        }

        private void InitializePlayer()
        {
            var playerObject = _attackerView != null ? _attackerView.gameObject : GameObject.Find(PlayerRootName);
            if (playerObject == null)
            {
                _logger.Warn(LogCategory.Core, "Player initialization skipped: player root not found.");
                return;
            }

            var player = playerObject.GetComponent<Player>();
            if (player == null)
            {
                player = playerObject.AddComponent<Player>();
            }

            player.Initialize(_inputReader, _eventBus);
        }

        private UnitEntity CreateUnitEntity(
            int unitId,
            string displayName,
            UnitFaction faction,
            int maxHp,
            int attack,
            int defense,
            ISkillDefinitionRepository skillRepository,
            SkillExecutor skillExecutor)
        {
            var entity = new UnitEntity(unitId, displayName, faction, maxHp, attack, defense);
            entity.AttachSkillComponent(new SkillComponent(entity, skillRepository, skillExecutor));
            return entity;
        }

        private void BindAttackerView()
        {
            _attackerView = BindViewFromScene(
                preferredName: PlayerRootName,
                fallbackPosition: Vector3.zero);
            _attackerView.Bind(_attacker);

            var controller = _attackerView.Controller;
            if (controller == null)
            {
                controller = _attackerView.gameObject.GetComponent<CharacterController>();
                if (controller == null)
                {
                    controller = _attackerView.gameObject.AddComponent<CharacterController>();
                }

                _attackerView.BindController(controller);
            }
        }

        private void BindDefenderView()
        {
            _defenderView = BindViewFromScene(
                preferredName: EnemyRootName,
                fallbackPosition: new Vector3(2.75f, 0f, 0f));
            _defenderView.Bind(_defender);
        }

        private void ResetBattle()
        {
            _buffSystem?.Clear(_attacker);
            _buffSystem?.Clear(_defender);
            _attacker.ResetForBattle();
            _defender.ResetForBattle();
            _nextCastSkillIndex = 0;
            _attackerView?.AnimationBridge?.ResetRuntimeState();
            _defenderView?.AnimationBridge?.ResetRuntimeState();
            PublishHpChanged(_attacker);
            PublishHpChanged(_defender);
            _logger.Info(LogCategory.Battle, "Battle reset complete.");
        }

        private void PublishHpChanged(UnitEntity unit)
        {
            var hpChangedEvent = new UnitHpChangedEvent(unit.UnitId, unit.CurrentHp, unit.MaxHp);
            _eventBus.Publish(in hpChangedEvent);
        }

        private void SubscribeAnimationEvents()
        {
            if (_animationEventsBound || _eventBus == null)
            {
                return;
            }

            _eventBus.Subscribe<SkillCastResolvedEvent>(OnSkillCastResolved);
            _eventBus.Subscribe<UnitDamagedEvent>(OnUnitDamaged);
            _eventBus.Subscribe<UnitDiedEvent>(OnUnitDied);
            _animationEventsBound = true;
        }

        private void UnsubscribeAnimationEvents()
        {
            if (!_animationEventsBound || _eventBus == null)
            {
                return;
            }

            _eventBus.Unsubscribe<SkillCastResolvedEvent>(OnSkillCastResolved);
            _eventBus.Unsubscribe<UnitDamagedEvent>(OnUnitDamaged);
            _eventBus.Unsubscribe<UnitDiedEvent>(OnUnitDied);
            _animationEventsBound = false;
        }

        private void OnSkillCastResolved(SkillCastResolvedEvent gameEvent)
        {
            if (_attacker != null && gameEvent.CasterId == _attacker.UnitId)
            {
                _attackerView?.AnimationBridge?.PlayAttack();
            }

            if (_defender != null && gameEvent.CasterId == _defender.UnitId)
            {
                _defenderView?.AnimationBridge?.PlayAttack();
            }
        }

        private void OnUnitDamaged(UnitDamagedEvent gameEvent)
        {
            if (_attacker != null && gameEvent.TargetUnitId == _attacker.UnitId)
            {
                _attackerView?.AnimationBridge?.PlayHit();
            }

            if (_defender != null && gameEvent.TargetUnitId == _defender.UnitId)
            {
                _defenderView?.AnimationBridge?.PlayHit();
            }
        }

        private void OnUnitDied(UnitDiedEvent gameEvent)
        {
            if (_attacker != null && gameEvent.UnitId == _attacker.UnitId)
            {
                _attackerView?.AnimationBridge?.PlayDie();
            }

            if (_defender != null && gameEvent.UnitId == _defender.UnitId)
            {
                _defenderView?.AnimationBridge?.PlayDie();
            }
        }

        private void OnCastPerformed()
        {
            _castRequested = true;
        }

        private void OnResetPerformed()
        {
            _resetRequested = true;
        }

        private SkillId GetNextCastSkillId()
        {
            if (_castSkillCycle.Length == 0)
            {
                return SkillId.BasicAttack;
            }

            var skillId = _castSkillCycle[_nextCastSkillIndex];
            _nextCastSkillIndex = (_nextCastSkillIndex + 1) % _castSkillCycle.Length;
            return skillId;
        }

        private UnitViewMono BindViewFromScene(string preferredName, Vector3 fallbackPosition)
        {
            var hostObject = GameObject.Find(preferredName);

            if (hostObject == null)
            {
                hostObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                hostObject.name = preferredName;
                hostObject.transform.position = fallbackPosition;
            }

            var unitView = hostObject.GetComponent<UnitViewMono>();
            if (unitView == null)
            {
                unitView = hostObject.AddComponent<UnitViewMono>();
            }

            var animator = hostObject.GetComponentInChildren<Animator>();
            if (animator != null)
            {
                unitView.BindAnimator(animator);
                unitView.BindModelRoot(animator.transform);
            }
            else
            {
                unitView.BindModelRoot(hostObject.transform);
            }

            unitView.EnsureAnimationBridge();

            return unitView;
        }

    }

    public static class BattleBootstrapInstaller
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            var activeScene = SceneManager.GetActiveScene();
            if (!activeScene.IsValid() ||
                !activeScene.path.EndsWith("SampleScene.unity", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (UnityEngine.Object.FindAnyObjectByType<BattleBootstrapMono>() != null)
            {
                return;
            }

            var bootstrapObject = new GameObject(nameof(BattleBootstrapMono));
            bootstrapObject.AddComponent<BattleBootstrapMono>();
        }
    }
}
