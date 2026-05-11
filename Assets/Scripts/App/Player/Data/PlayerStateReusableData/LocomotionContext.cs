using BattleFramework.Battle.Views;
using BattleFramework.Core.Events;
using BattleFramework.Core.Input;
using UnityEngine;

namespace BattleFramework.App
{
    public sealed class LocomotionContext
    {
        public IPlayerInputReader Input { get; set; }
        public CharacterController Controller { get; set; }
        public Transform Transform { get; set; }
        public Transform CameraTransform { get; set; }
        public UnitAnimationBridgeMono AnimationBridge { get; set; }
        public PlayerMovementData MovementData { get; set; }
        public PlayerLocomotionStateMachine LocomotionStateMachine { get; set; }
        public IEventBus EventBus { get; set; }
    }
}
