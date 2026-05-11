using System;
using BattleFramework.Core.FSM;
using UnityEngine;

namespace BattleFramework.App
{
    public sealed class GroundedIdleState : IState<LocomotionStateId>
    {
        private readonly LocomotionContext _context;
        private readonly LocomotionRuntimeData _runtimeData;

        public GroundedIdleState(LocomotionStateId id, LocomotionContext context, LocomotionRuntimeData runtimeData)
        {
            if (id != LocomotionStateId.Idle)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "GroundedIdleState only supports Idle.");
            }

            Id = id;
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _runtimeData = runtimeData ?? throw new ArgumentNullException(nameof(runtimeData));
        }

        public LocomotionStateId Id { get; }

        public void Enter()
        {
            // Idle is the final settled state after stop animation has finished.
            _runtimeData.HorizontalVelocity = Vector3.zero;
            _runtimeData.VerticalVelocity = 0f;
            _runtimeData.CurrentMoveSpeed01 = 0f;
            _runtimeData.StopRequested = false;
            _runtimeData.StopWindowOpen = false;
            _runtimeData.StopAnimationFinished = false;

            _context.AnimationBridge?.SetIsRun(false);
            _context.AnimationBridge?.SetMoveSpeed(0f);
        }

        public void Tick(float deltaTime)
        {
            if (!HasMoveInput())
            {
                return;
            }

            var movementData = _context.MovementData ?? PlayerMovementData.CreateDefault();
            var targetState = GetMoveMagnitude() >= movementData.RunInputThreshold
                ? LocomotionStateId.Run
                : LocomotionStateId.Walk;

            _context.LocomotionStateMachine.ChangeState(targetState);
        }

        public void Exit()
        {
        }

        private bool HasMoveInput()
        {
            return _runtimeData.MoveIsPressed || GetMoveMagnitude() > 0.01f;
        }

        private float GetMoveMagnitude()
        {
            return _context.Input == null ? 0f : Mathf.Clamp01(_context.Input.MoveAxis.magnitude);
        }
    }
}
