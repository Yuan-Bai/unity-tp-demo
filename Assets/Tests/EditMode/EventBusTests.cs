using BattleFramework.Core.Events;
using NUnit.Framework;

namespace BattleFramework.Tests.EditMode
{
    public sealed class EventBusTests
    {
        private readonly struct TestDamageEvent : IGameEvent
        {
            public TestDamageEvent(int value)
            {
                Value = value;
            }

            public int Value { get; }
        }

        private readonly struct TestHealEvent : IGameEvent
        {
            public TestHealEvent(int value)
            {
                Value = value;
            }

            public int Value { get; }
        }

        [Test]
        public void Publish_AfterSubscribe_InvokesMatchingHandler()
        {
            var bus = new EventBus();
            var callCount = 0;
            var observedValue = -1;

            void Handler(TestDamageEvent gameEvent)
            {
                callCount++;
                observedValue = gameEvent.Value;
            }

            bus.Subscribe<TestDamageEvent>(Handler);

            var publishedEvent = new TestDamageEvent(32);
            bus.Publish(in publishedEvent);

            Assert.AreEqual(1, callCount);
            Assert.AreEqual(32, observedValue);
        }

        [Test]
        public void Publish_DifferentEventType_DoesNotInvokeOtherHandlers()
        {
            var bus = new EventBus();
            var callCount = 0;

            void Handler(TestDamageEvent _)
            {
                callCount++;
            }

            bus.Subscribe<TestDamageEvent>(Handler);

            var publishedEvent = new TestHealEvent(20);
            bus.Publish(in publishedEvent);

            Assert.AreEqual(0, callCount);
        }

        [Test]
        public void Unsubscribe_StopsHandlerInvocation()
        {
            var bus = new EventBus();
            var callCount = 0;

            void Handler(TestDamageEvent _)
            {
                callCount++;
            }

            bus.Subscribe<TestDamageEvent>(Handler);
            bus.Unsubscribe<TestDamageEvent>(Handler);

            var publishedEvent = new TestDamageEvent(13);
            bus.Publish(in publishedEvent);

            Assert.AreEqual(0, callCount);
        }
    }
}
