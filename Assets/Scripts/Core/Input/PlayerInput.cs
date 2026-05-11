using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BattleFramework.Core.Input
{
    public interface IPlayerInputReader
    {
        Vector2 MoveAxis { get; }
        Vector2 LookAxis { get; }
        float ZoomDelta { get; }
        bool CastPressedThisFrame { get; }
        bool ResetPressedThisFrame { get; }
        bool MoveCanceledThisFrame { get; }
        bool MoveIsPressed { get; }
    }

    [DisallowMultipleComponent]
    public sealed class PlayerInput : MonoBehaviour, IPlayerInputReader
    {
        public event Action CastPerformed;
        public event Action ResetPerformed;

        private PlayerInputActions _inputActions;
        private InputAction _attackAction;
        private InputAction _moveAction;
        private InputAction _lookAction;
        private InputAction _zoomAction;
        private InputAction _resetAction;

        public Vector2 MoveAxis => _moveAction == null ? Vector2.zero : _moveAction.ReadValue<Vector2>();
        public Vector2 LookAxis => _lookAction == null ? Vector2.zero : _lookAction.ReadValue<Vector2>();
        public float ZoomDelta => _zoomAction == null ? 0f : _zoomAction.ReadValue<Vector2>().y;
        public bool CastPressedThisFrame { get; private set; }
        public bool ResetPressedThisFrame { get; private set; }
        public bool MoveCanceledThisFrame { get; private set; }
        public bool MoveIsPressed { get; private set; }

        private void Awake()
        {
            _inputActions = new PlayerInputActions();
            var playerActions = _inputActions.Player;

            _attackAction = playerActions.Attack;
            _moveAction = playerActions.Move;
            _lookAction = playerActions.Look;
            _zoomAction = playerActions.Zoom;
            _resetAction = playerActions.Reset;

            _attackAction.performed += OnAttackPerformed;
            _resetAction.performed += OnResetPerformed;

            // Movement uses edge events for stop intent, plus MoveAxis for continuous direction.
            _moveAction.canceled += OnMoveCanceled;
            _moveAction.started += OnMoveStarted;
        }

        private void OnEnable()
        {
            _inputActions?.Enable();
        }

        private void OnDisable()
        {
            _inputActions?.Disable();
            MoveIsPressed = false;
            ClearFrameInputs();
        }

        private void LateUpdate()
        {
            ClearFrameInputs();
        }

        private void OnDestroy()
        {
            if (_attackAction != null)
            {
                _attackAction.performed -= OnAttackPerformed;
            }

            if (_resetAction != null)
            {
                _resetAction.performed -= OnResetPerformed;
            }

            if (_moveAction != null)
            {
                _moveAction.canceled -= OnMoveCanceled;
                _moveAction.started -= OnMoveStarted;
            }

            _inputActions?.Dispose();
            _inputActions = null;
            _attackAction = null;
            _moveAction = null;
            _lookAction = null;
            _zoomAction = null;
            _resetAction = null;
        }

        private void OnAttackPerformed(InputAction.CallbackContext _)
        {
            CastPressedThisFrame = true;
            CastPerformed?.Invoke();
        }

        private void OnResetPerformed(InputAction.CallbackContext _)
        {
            ResetPressedThisFrame = true;
            ResetPerformed?.Invoke();
        }

        private void OnMoveCanceled(InputAction.CallbackContext _)
        {
            MoveCanceledThisFrame = true;
            MoveIsPressed = false;
        }

        private void OnMoveStarted(InputAction.CallbackContext _)
        {
            MoveIsPressed = true;
        }

        private void ClearFrameInputs()
        {
            CastPressedThisFrame = false;
            ResetPressedThisFrame = false;
            MoveCanceledThisFrame = false;
        }
    }
}
