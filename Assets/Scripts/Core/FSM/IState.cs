using System;

namespace BattleFramework.Core.FSM
{
    public interface IState<TStateId> where TStateId : struct, Enum
    {
        TStateId Id { get; }
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }
}
