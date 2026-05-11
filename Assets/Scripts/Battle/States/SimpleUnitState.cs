using BattleFramework.Core.FSM;

namespace BattleFramework.Battle.States
{
    internal sealed class SimpleUnitState : IState<UnitState>
    {
        public SimpleUnitState(UnitState id)
        {
            Id = id;
        }

        public UnitState Id { get; }

        public void Enter()
        {
        }

        public void Tick(float deltaTime)
        {
        }

        public void Exit()
        {
        }
    }
}
