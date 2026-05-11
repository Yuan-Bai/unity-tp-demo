using System;
using System.Collections.Generic;

namespace BattleFramework.Core.FSM
{
    public sealed class StateMachine<TStateId> where TStateId : struct, Enum
    {
        private readonly Dictionary<TStateId, IState<TStateId>> _states =
            new Dictionary<TStateId, IState<TStateId>>();

        private IState<TStateId> _currentState;

        public TStateId CurrentStateId { get; private set; }

        public void AddState(IState<TStateId> state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (_states.ContainsKey(state.Id))
            {
                throw new InvalidOperationException($"State already registered: {state.Id}.");
            }

            _states[state.Id] = state;
        }

        public bool ChangeState(TStateId newState)
        {
            if (_currentState != null &&
                EqualityComparer<TStateId>.Default.Equals(_currentState.Id, newState))
            {
                return false;
            }

            if (!_states.TryGetValue(newState, out var nextState))
            {
                throw new InvalidOperationException($"State not registered: {newState}.");
            }

            _currentState?.Exit();
            _currentState = nextState;
            CurrentStateId = nextState.Id;
            _currentState.Enter();
            return true;
        }

        public void Tick(float deltaTime)
        {
            _currentState?.Tick(deltaTime);
        }
    }
}
