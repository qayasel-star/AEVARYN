using UnityEngine;

namespace AEVARYN.Player
{
    /// <summary>Drives a player Animator from CharacterController motion without coupling gameplay to art assets.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerAnimationDriver : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string speedParameter = "MoveSpeed";
        [SerializeField] private string groundedParameter = "Grounded";
        [SerializeField] private string attackTrigger = "Attack";
        [SerializeField] private string dodgeTrigger = "Dodge";
        [SerializeField] private string deathTrigger = "Death";
        [SerializeField] private float dampTime = 0.1f;

        private CharacterController _controller;
        private int _speedHash, _groundedHash, _attackHash, _dodgeHash, _deathHash;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
            _speedHash = Animator.StringToHash(speedParameter);
            _groundedHash = Animator.StringToHash(groundedParameter);
            _attackHash = Animator.StringToHash(attackTrigger);
            _dodgeHash = Animator.StringToHash(dodgeTrigger);
            _deathHash = Animator.StringToHash(deathTrigger);
        }

        private void Update()
        {
            if (animator == null || _controller == null) return;
            Vector3 velocity = _controller.velocity;
            velocity.y = 0f;
            animator.SetFloat(_speedHash, velocity.magnitude, dampTime, Time.deltaTime);
            animator.SetBool(_groundedHash, _controller.isGrounded);
        }

        public void PlayAttack() { if (animator != null) animator.SetTrigger(_attackHash); }
        public void PlayDodge() { if (animator != null) animator.SetTrigger(_dodgeHash); }
        public void PlayDeath() { if (animator != null) animator.SetTrigger(_deathHash); }
    }
}
