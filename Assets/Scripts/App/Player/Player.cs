using BattleFramework.Battle.Views;
using BattleFramework.Core.Events;
using BattleFramework.Core.Input;
using UnityEngine;

namespace BattleFramework.App
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class Player : MonoBehaviour
    {
        [SerializeField] private PlayerDataSO playerData;

        private IPlayerInputReader _inputReader;
        private IEventBus _eventBus;
        private PlayerLocomotionStateMachine _locomotionStateMachine;
        private LocomotionContext _context;
        private LocomotionRuntimeData _runtimeData;
        private FootPhaseSetter _footPhaseSetter;
        private bool _statesRegistered;
        private bool _isInitialized;

        public float CurrentMoveSpeed01 => _runtimeData != null ? _runtimeData.CurrentMoveSpeed01 : 0f;

        private void Awake()
        {
            EnsureRuntimeObjects();
        }

        public void Initialize(IPlayerInputReader inputReader, IEventBus eventBus)
        {
            if (inputReader == null)
            {
                Debug.LogError("[BattleFramework][Core] Player initialization failed: inputReader is null.");
                return;
            }

            if (eventBus == null)
            {
                Debug.LogError("[BattleFramework][Core] Player initialization failed: eventBus is null.");
                return;
            }

            _inputReader = inputReader;
            _eventBus = eventBus;

            EnsureRuntimeObjects();
            InitializeFootPhaseSetter();
            RegisterStatesIfNeeded();

            _locomotionStateMachine.ChangeState(LocomotionStateId.Idle);
            _isInitialized = true;
        }

        private void Update()
        {
            if (!_isInitialized)
            {
                return;
            }

            SyncRuntimeInput();
            _locomotionStateMachine.Tick(Time.deltaTime);
        }

        private void EnsureRuntimeObjects()
        {
            if (_locomotionStateMachine == null)
            {
                _locomotionStateMachine = new PlayerLocomotionStateMachine();
            }

            if (_runtimeData == null)
            {
                _runtimeData = new LocomotionRuntimeData();
            }

            if (_context == null)
            {
                _context = new LocomotionContext();
            }

            var controller = GetComponent<CharacterController>();
            if (controller == null)
            {
                controller = gameObject.AddComponent<CharacterController>();
            }

            var unitView = GetComponent<UnitViewMono>();
            var animationBridge = unitView != null ? unitView.AnimationBridge : GetComponentInChildren<UnitAnimationBridgeMono>();

            _context.Input = _inputReader;
            _context.Controller = controller;
            _context.Transform = transform;
            _context.CameraTransform = Camera.main != null ? Camera.main.transform : null;
            _context.AnimationBridge = animationBridge;
            _context.MovementData = playerData != null ? playerData.PlayerMovementData : PlayerMovementData.CreateDefault();
            _context.LocomotionStateMachine = _locomotionStateMachine;
            _context.EventBus = _eventBus;
        }

        private void InitializeFootPhaseSetter()
        {
            if (_footPhaseSetter == null)
            {
                _footPhaseSetter = GetComponentInChildren<FootPhaseSetter>(true);
            }

            _footPhaseSetter?.Initialize(_eventBus);
        }

        private void RegisterStatesIfNeeded()
        {
            if (_statesRegistered)
            {
                return;
            }

            _locomotionStateMachine.AddState(new GroundedIdleState(LocomotionStateId.Idle, _context, _runtimeData));
            _locomotionStateMachine.AddState(new GroundedMoveState(LocomotionStateId.Walk, _context, _runtimeData));
            _locomotionStateMachine.AddState(new GroundedMoveState(LocomotionStateId.Run, _context, _runtimeData));
            _locomotionStateMachine.AddState(new GroundedStopState(LocomotionStateId.MoveStopping, _context, _runtimeData));
            _statesRegistered = true;
        }

        private void SyncRuntimeInput()
        {
            if (_inputReader == null)
            {
                _runtimeData.MoveIsPressed = false;
                return;
            }

            // The sticky flag is paired with the live axis to survive input-system edge cases.
            _runtimeData.MoveIsPressed = _inputReader.MoveIsPressed || _inputReader.MoveAxis.sqrMagnitude > 0.0001f;
        }
    }
}
