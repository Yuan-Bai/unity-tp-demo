using BattleFramework.Battle.Entities;
using UnityEngine;

namespace BattleFramework.Battle.Views
{
    public sealed class UnitViewMono : MonoBehaviour
    {
        [SerializeField] private Transform modelRoot;
        [SerializeField] private Animator animator;
        [SerializeField] private CharacterController controller;
        [SerializeField] private UnitAnimationBridgeMono animationBridge;

        public UnitEntity Entity { get; private set; }
        public Transform ModelRoot => modelRoot != null ? modelRoot : transform;
        public Animator Animator => animator;
        public CharacterController Controller => controller;
        public UnitAnimationBridgeMono AnimationBridge => animationBridge;

        private void Reset()
        {
            if (modelRoot == null)
            {
                modelRoot = transform;
            }

            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }

            if (controller == null)
            {
                controller = GetComponent<CharacterController>();
            }

            if (animationBridge == null)
            {
                animationBridge = GetComponentInChildren<UnitAnimationBridgeMono>();
            }
        }

        public void Bind(UnitEntity entity)
        {
            Entity = entity;
            var bridge = EnsureAnimationBridge();
            bridge?.ResetRuntimeState();
        }

        public void BindAnimator(Animator boundAnimator)
        {
            animator = boundAnimator;
            var bridge = EnsureAnimationBridge();
            if (bridge != null)
            {
                bridge.SetAnimator(animator);
            }
        }

        public void BindController(CharacterController boundController)
        {
            controller = boundController;
        }

        public void BindModelRoot(Transform boundRoot)
        {
            modelRoot = boundRoot;
        }

        public UnitAnimationBridgeMono EnsureAnimationBridge()
        {
            if (animationBridge == null)
            {
                animationBridge = GetComponentInChildren<UnitAnimationBridgeMono>();
            }

            if (animationBridge == null)
            {
                animationBridge = gameObject.AddComponent<UnitAnimationBridgeMono>();
            }

            if (animator != null)
            {
                animationBridge.SetAnimator(animator);
            }

            return animationBridge;
        }
    }

    public sealed class UnitAnimationBridgeMono : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string moveSpeedParam = "MoveSpeed";
        [SerializeField] private string attackTrigger = "Attack";
        [SerializeField] private string hitTrigger = "Hit";
        [SerializeField] private string deadTrigger = "Dead";

        private bool _isDead;

        private void Reset()
        {
            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }
        }

        public void SetAnimator(Animator targetAnimator)
        {
            animator = targetAnimator;
        }

        public void SetMoveSpeed(float speed01)
        {
            if (animator == null || _isDead)
            {
                return;
            }

            animator.SetFloat(moveSpeedParam, Mathf.Clamp01(speed01));
        }

        public void SetIsRun(bool isRun)
        {
            if (animator == null || _isDead)
            {
                return;
            }

            animator.SetBool("IsRun", isRun);
        }

        public void PlayAttack()
        {
            if (animator == null || _isDead)
            {
                return;
            }

            animator.SetTrigger(attackTrigger);
        }

        public void PlayHit()
        {
            if (animator == null || _isDead)
            {
                return;
            }

            animator.SetTrigger(hitTrigger);
        }

        public void PlayDie()
        {
            if (animator == null)
            {
                return;
            }

            _isDead = true;
            animator.SetTrigger(deadTrigger);
        }

        public void ResetRuntimeState()
        {
            _isDead = false;
            if (animator == null)
            {
                return;
            }

            // TODO(student): If you use animation layers, reset each layer state explicitly here.
            animator.ResetTrigger(attackTrigger);
            animator.ResetTrigger(hitTrigger);
            animator.ResetTrigger(deadTrigger);
            animator.SetFloat(moveSpeedParam, 0f);
        }
    }
}
