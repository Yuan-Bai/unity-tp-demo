using BattleFramework.Battle.Events;
using BattleFramework.Core.Events;
using UnityEngine;

namespace BattleFramework.App
{
    public sealed class FootPhaseSetter : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        private IEventBus _eventBus;

        private void Awake()
        {
            EnsureAnimator();
        }

        public void Initialize(IEventBus eventBus)
        {
            _eventBus = eventBus;
            EnsureAnimator();
        }

        public void OpenLeftStopWindow()
        {
            // Animation event: left foot phase can enter a stop animation.
            if (EnsureAnimator())
            {
                animator.SetBool("IsLeftFoot", true);
                animator.SetBool("CanStop", true);
            }

            PublishStopWindow(true);
        }

        public void OpenRightStopWindow()
        {
            // Animation event: right foot phase can enter a stop animation.
            if (EnsureAnimator())
            {
                animator.SetBool("IsLeftFoot", false);
                animator.SetBool("CanStop", true);
            }

            PublishStopWindow(true);
        }

        public void CloseStopWindow()
        {
            // Animation event: outside the foot-matched stop window.
            if (EnsureAnimator())
            {
                animator.SetBool("CanStop", false);
            }

            PublishStopWindow(false);
        }

        public void AnimationFinished()
        {
            // Animation event placed at the end of non-looping stop clips.
            _eventBus?.Publish(new AnimationFinishedEvent(true));
        }

        private void PublishStopWindow(bool isOpen)
        {
            _eventBus?.Publish(new EnterFinishWindowEvent(isOpen));
        }

        private bool EnsureAnimator()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }

            return animator != null;
        }
    }
}
