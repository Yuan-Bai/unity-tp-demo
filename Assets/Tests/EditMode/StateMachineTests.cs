using System;
using System.Collections.Generic;
using BattleFramework.Core.FSM;
using NUnit.Framework;

namespace BattleFramework.Tests.EditMode
{
    public sealed class StateMachineTests
    {
        private enum TestStateId
        {
            Idle = 0,
            Cast = 1
        }

        private sealed class TestState : IState<TestStateId>
        {
            private readonly List<string> _orderLog;

            public TestState(TestStateId id, List<string> orderLog)
            {
                Id = id;
                _orderLog = orderLog;
            }

            public TestStateId Id { get; }
            public int EnterCount { get; private set; }
            public int ExitCount { get; private set; }
            public int TickCount { get; private set; }

            public void Enter()
            {
                EnterCount++;
                _orderLog.Add($"{Id}:Enter");
            }

            public void Tick(float deltaTime)
            {
                TickCount++;
            }

            public void Exit()
            {
                ExitCount++;
                _orderLog.Add($"{Id}:Exit");
            }
        }

        [Test]
        public void ChangeState_TriggersExitThenEnter()
        {
            var order = new List<string>();
            var machine = new StateMachine<TestStateId>();
            var idle = new TestState(TestStateId.Idle, order);
            var cast = new TestState(TestStateId.Cast, order);

            machine.AddState(idle);
            machine.AddState(cast);

            machine.ChangeState(TestStateId.Idle);
            machine.ChangeState(TestStateId.Cast);

            CollectionAssert.AreEqual(
                new[] { "Idle:Enter", "Idle:Exit", "Cast:Enter" },
                order);
            Assert.AreEqual(TestStateId.Cast, machine.CurrentStateId);
        }

        [Test]
        public void ChangeState_SameState_ReturnsFalseAndDoesNotReEnter()
        {
            var machine = new StateMachine<TestStateId>();
            var log = new List<string>();
            var idle = new TestState(TestStateId.Idle, log);
            var cast = new TestState(TestStateId.Cast, log);

            machine.AddState(idle);
            machine.AddState(cast);
            machine.ChangeState(TestStateId.Idle);

            var changed = machine.ChangeState(TestStateId.Idle);

            Assert.IsFalse(changed);
            Assert.AreEqual(1, idle.EnterCount);
            Assert.AreEqual(0, idle.ExitCount);
        }

        [Test]
        public void Tick_UpdatesOnlyCurrentState()
        {
            var machine = new StateMachine<TestStateId>();
            var log = new List<string>();
            var idle = new TestState(TestStateId.Idle, log);
            var cast = new TestState(TestStateId.Cast, log);

            machine.AddState(idle);
            machine.AddState(cast);
            machine.ChangeState(TestStateId.Idle);
            machine.Tick(0.016f);
            machine.ChangeState(TestStateId.Cast);
            machine.Tick(0.016f);

            Assert.AreEqual(1, idle.TickCount);
            Assert.AreEqual(1, cast.TickCount);
        }
    }
}
