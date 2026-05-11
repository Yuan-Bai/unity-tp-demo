using System;
using BattleFramework.Battle.Events;
using BattleFramework.Core.FSM;
using UnityEngine;

namespace BattleFramework.App
{
    public sealed class GroundedStopState : IState<LocomotionStateId>
    {
        private enum StopPhase
        {
            WaitingForFootWindow,
            PlayingStopAnimation,
        }

        private readonly LocomotionContext _context;
        private readonly LocomotionRuntimeData _runtimeData;
        private StopPhase _phase;

        public GroundedStopState(LocomotionStateId id, LocomotionContext context, LocomotionRuntimeData runtimeData)
        {
            if (id != LocomotionStateId.MoveStopping)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "GroundedStopState only supports MoveStopping.");
            }

            Id = id;
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _runtimeData = runtimeData ?? throw new ArgumentNullException(nameof(runtimeData));

            if (_context.EventBus == null)
            {
                throw new ArgumentNullException(nameof(_context.EventBus), "GroundedStopState requires an event bus.");
            }

            _context.EventBus.Subscribe<EnterFinishWindowEvent>(OnEnterFinishWindow);
            _context.EventBus.Subscribe<AnimationFinishedEvent>(OnAnimationFinished);
        }

        public LocomotionStateId Id { get; }

        public void Enter()
        {
            // Stop state owns the time between input release and final Idle.
            _phase = StopPhase.WaitingForFootWindow;
            _runtimeData.StopRequested = true;
            _runtimeData.StopAnimationFinished = false;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f || _context.Controller == null)
            {
                return;
            }

            if (ShouldResumeMove())
            {
                _runtimeData.StopRequested = false;
                _runtimeData.StopAnimationFinished = false;
                ChangeToMoveState();
                return;
            }

            Decelerate(deltaTime);
            MoveController(deltaTime);

            if (_phase == StopPhase.WaitingForFootWindow)
            {
                TryEnterStopAnimation();
                return;
            }

            if (_runtimeData.StopAnimationFinished)
            {
                _context.LocomotionStateMachine.ChangeState(LocomotionStateId.Idle);
            }
        }

        public void Exit()
        {
        }

        private bool ShouldResumeMove()
        {
            return _runtimeData.MoveIsPressed && _context.Input != null && _context.Input.MoveAxis.sqrMagnitude > 0.0001f;
        }

        private void ChangeToMoveState()
        {
            var movementData = _context.MovementData ?? PlayerMovementData.CreateDefault();
            var targetState = Mathf.Clamp01(_context.Input.MoveAxis.magnitude) >= movementData.RunInputThreshold
                ? LocomotionStateId.Run
                : LocomotionStateId.Walk;

            _context.LocomotionStateMachine.ChangeState(targetState);
        }

        private void Decelerate(float deltaTime)
        {
            var movementData = _context.MovementData ?? PlayerMovementData.CreateDefault();
            _runtimeData.HorizontalVelocity = Vector3.MoveTowards(
                _runtimeData.HorizontalVelocity,
                Vector3.zero,
                movementData.PlayerIdleData.StopDamping * deltaTime);

            ApplyVerticalVelocity(deltaTime, movementData.PlayerIdleData);
        }

        private void ApplyVerticalVelocity(float deltaTime, PlayerIdleData idleData)
        {
            if (_context.Controller.isGrounded && _runtimeData.VerticalVelocity < 0f)
            {
                _runtimeData.VerticalVelocity = -idleData.GroundedSnapSpeed;
            }

            _runtimeData.VerticalVelocity += Physics.gravity.y * deltaTime;
        }

        private void MoveController(float deltaTime)
        {
            var velocity = _runtimeData.HorizontalVelocity + Vector3.up * _runtimeData.VerticalVelocity;
            _context.Controller.Move(velocity * deltaTime);
        }

        private void TryEnterStopAnimation()
        {
            if (!_runtimeData.StopWindowOpen)
            {
                // Keep the previous MoveSpeed so MoveBlend stays in walk/run until the foot window opens.
                return;
            }

            _phase = StopPhase.PlayingStopAnimation;
            _context.AnimationBridge?.SetMoveSpeed(0f);
        }

        private void OnEnterFinishWindow(EnterFinishWindowEvent gameEvent)
        {
            _runtimeData.StopWindowOpen = gameEvent.IsEnter;
        }

        private void OnAnimationFinished(AnimationFinishedEvent gameEvent)
        {
            if (gameEvent.IsFinished)
            {
                _runtimeData.StopAnimationFinished = true;
            }
        }
    }
}
