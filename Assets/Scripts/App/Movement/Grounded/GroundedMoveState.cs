using System;
using BattleFramework.Core.FSM;
using UnityEngine;

namespace BattleFramework.App
{
    public sealed class GroundedMoveState : IState<LocomotionStateId>
    {
        private readonly LocomotionContext _context;
        private readonly LocomotionRuntimeData _runtimeData;

        public GroundedMoveState(LocomotionStateId id, LocomotionContext context, LocomotionRuntimeData runtimeData)
        {
            if (id != LocomotionStateId.Walk &&
                id != LocomotionStateId.Run)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "GroundedMoveState only supports Walk/Run.");
            }

            Id = id;
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _runtimeData = runtimeData ?? throw new ArgumentNullException(nameof(runtimeData));
        }

        public LocomotionStateId Id { get; }

        public void Enter()
        {
            _runtimeData.StopRequested = false;
            _runtimeData.StopAnimationFinished = false;
            _context.AnimationBridge?.SetIsRun(Id == LocomotionStateId.Run);
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f ||
                _context.Controller == null ||
                _context.Transform == null ||
                _context.Input == null)
            {
                return;
            }

            if (ShouldStartStop())
            {
                // Stop starts as soon as input is released, even if Animator is still in MoveBlend.
                _runtimeData.StopRequested = true;
                _context.LocomotionStateMachine.ChangeState(LocomotionStateId.MoveStopping);
                return;
            }

            var movementData = _context.MovementData ?? PlayerMovementData.CreateDefault();
            _runtimeData.RawMoveInput = _context.Input.MoveAxis;
            _runtimeData.WorldMoveDirection = BuildCameraRelativeDirection(_runtimeData.RawMoveInput);

            var targetSpeed = GetTargetSpeed(movementData);
            var acceleration = GetAcceleration(movementData);
            var targetHorizontalVelocity = _runtimeData.WorldMoveDirection * targetSpeed;
            _runtimeData.HorizontalVelocity = Vector3.MoveTowards(
                _runtimeData.HorizontalVelocity,
                targetHorizontalVelocity,
                acceleration * deltaTime);

            ApplyVerticalVelocity(deltaTime, movementData.PlayerIdleData);
            MoveController(deltaTime);
            RotateToMoveDirection(deltaTime, movementData.RotationSpeed);
            UpdateAnimationSpeed(movementData);
        }

        public void Exit()
        {
        }

        private bool ShouldStartStop()
        {
            if (_context.Input.MoveCanceledThisFrame)
            {
                return true;
            }

            return !_runtimeData.MoveIsPressed && _context.Input.MoveAxis.sqrMagnitude < 0.0001f;
        }

        private Vector3 BuildCameraRelativeDirection(Vector2 moveInput)
        {
            var cameraTransform = _context.CameraTransform;
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
                _context.CameraTransform = cameraTransform;
            }

            if (cameraTransform == null)
            {
                var fallback = new Vector3(moveInput.x, 0f, moveInput.y);
                return fallback.sqrMagnitude > 1f ? fallback.normalized : fallback;
            }

            var cameraForward = cameraTransform.forward;
            cameraForward.y = 0f;
            cameraForward.Normalize();

            var cameraRight = cameraTransform.right;
            cameraRight.y = 0f;
            cameraRight.Normalize();

            var moveDirection = cameraForward * moveInput.y + cameraRight * moveInput.x;
            return moveDirection.sqrMagnitude > 1f ? moveDirection.normalized : moveDirection;
        }

        private float GetTargetSpeed(PlayerMovementData movementData)
        {
            switch (Id)
            {
                case LocomotionStateId.Walk:
                    return movementData.PlayerWalkData.Speed;
                case LocomotionStateId.Run:
                    return movementData.PlayerRunData.Speed;
                default:
                    return 0f;
            }
        }

        private float GetAcceleration(PlayerMovementData movementData)
        {
            switch (Id)
            {
                case LocomotionStateId.Walk:
                    return movementData.PlayerWalkData.Acceleration;
                case LocomotionStateId.Run:
                    return movementData.PlayerRunData.Acceleration;
                default:
                    return movementData.PlayerIdleData.StopDamping;
            }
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

        private void RotateToMoveDirection(float deltaTime, float rotationSpeed)
        {
            if (_runtimeData.WorldMoveDirection.sqrMagnitude < 0.0001f)
            {
                return;
            }

            var targetRotation = Quaternion.LookRotation(_runtimeData.WorldMoveDirection, Vector3.up);
            _context.Transform.rotation = Quaternion.Slerp(
                _context.Transform.rotation,
                targetRotation,
                rotationSpeed * deltaTime);
        }

        private void UpdateAnimationSpeed(PlayerMovementData movementData)
        {
            var horizontalSpeed = new Vector3(
                _runtimeData.HorizontalVelocity.x,
                0f,
                _runtimeData.HorizontalVelocity.z).magnitude;

            var maxSpeed = Mathf.Max(0.01f, movementData.PlayerRunData.Speed);
            _runtimeData.CurrentMoveSpeed01 = Mathf.Clamp01(horizontalSpeed / maxSpeed);
            _context.AnimationBridge?.SetMoveSpeed(_runtimeData.CurrentMoveSpeed01);
        }
    }
}
