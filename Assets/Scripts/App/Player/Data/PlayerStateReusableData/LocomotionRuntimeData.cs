using UnityEngine;

namespace BattleFramework.App
{
    public sealed class LocomotionRuntimeData
    {
        // Raw input is cached so Stop can keep the last move direction after input is released.
        public Vector2 RawMoveInput;

        // World direction and velocity are gameplay state, not Animator state.
        public Vector3 WorldMoveDirection;
        public Vector3 HorizontalVelocity;
        public float VerticalVelocity;

        // Animator MoveSpeed value normalized to the run speed.
        public float CurrentMoveSpeed01;

        // Stop is an intent phase: input was released, but the Animator may still be in MoveBlend.
        public bool StopRequested;
        public bool MoveIsPressed;

        // These are driven by animation events from FootPhaseSetter.
        public bool StopWindowOpen;
        public bool StopAnimationFinished;
    }
}
