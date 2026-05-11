using BattleFramework.Core.FSM;

namespace BattleFramework.App
{
    public sealed class PlayerLocomotionStateMachine
    {
        private readonly StateMachine<LocomotionStateId> _fsm = new();

        public LocomotionStateId CurrentState => _fsm.CurrentStateId;
        public void AddState(IState<LocomotionStateId> state) => _fsm.AddState(state);
        public bool ChangeState(LocomotionStateId id) => _fsm.ChangeState(id);
        public void Tick(float dt) => _fsm.Tick(dt);
    }
}
