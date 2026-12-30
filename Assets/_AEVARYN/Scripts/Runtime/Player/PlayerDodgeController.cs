using System.Collections;
using UnityEngine;
using AEVARYN.Combat;

namespace AEVARYN.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerDodgeController : MonoBehaviour
    {
        [SerializeField] private float dodgeDistance = 4.2f;
        [SerializeField] private float dodgeDuration = 0.28f;
        [SerializeField] private float invulnerabilityFraction = 0.65f;
        [SerializeField] private float staminaCost = 25f;
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float staminaRegen = 18f;
        [SerializeField] private float regenDelay = 0.7f;
        [SerializeField] private HealthComponent health;
        [SerializeField] private PlayerAnimationDriver animationDriver;
        private CharacterController _controller;
        private float _stamina;
        private float _lastSpend;
        private bool _dodging;

        public float Stamina => _stamina;
        public float MaxStamina => maxStamina;
        public bool IsDodging => _dodging;

        public bool TrySpendStamina(float amount)
        {
            if (amount <= 0f) return true;
            if (_stamina < amount) return false;
            _stamina -= amount;
            _lastSpend = Time.time;
            return true;
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (health == null) health = GetComponent<HealthComponent>();
            if (animationDriver == null) animationDriver = GetComponent<PlayerAnimationDriver>();
            _stamina = maxStamina;
        }

        private void Update()
        {
            if (!_dodging && Time.time >= _lastSpend + regenDelay)
                _stamina = Mathf.Min(maxStamina, _stamina + staminaRegen * Time.deltaTime);
            if (Input.GetKeyDown(KeyCode.Space)) TryDodge();
        }

        public bool TryDodge()
        {
            if (_dodging || _stamina < staminaCost || !_controller.enabled) return false;
            _stamina -= staminaCost;
            _lastSpend = Time.time;
            Vector3 direction = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            if (direction.sqrMagnitude < 0.01f) direction = transform.forward;
            else direction = transform.TransformDirection(direction.normalized);
            StartCoroutine(DodgeRoutine(direction.normalized));
            return true;
        }

        private IEnumerator DodgeRoutine(Vector3 direction)
        {
            _dodging = true;
            if (animationDriver != null) animationDriver.PlayDodge();
            float elapsed = 0f;
            float invulnerableUntil = dodgeDuration * Mathf.Clamp01(invulnerabilityFraction);
            if (health != null) health.SetInvulnerable(true);
            while (elapsed < dodgeDuration)
            {
                float step = Mathf.Min(Time.deltaTime, dodgeDuration - elapsed);
                float speed = dodgeDistance / dodgeDuration;
                _controller.Move(direction * speed * step);
                elapsed += step;
                if (elapsed >= invulnerableUntil && health != null) health.SetInvulnerable(false);
                yield return null;
            }
            if (health != null) health.SetInvulnerable(false);
            _dodging = false;
        }

        private void OnDisable()
        {
            if (health != null) health.SetInvulnerable(false);
            _dodging = false;
        }
    }
}
