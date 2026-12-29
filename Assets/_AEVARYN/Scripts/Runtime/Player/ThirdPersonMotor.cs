using UnityEngine;

namespace AEVARYN.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ThirdPersonMotor : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField, Min(0)] private float moveSpeed = 5.2f;
        [SerializeField, Min(0)] private float rotationSpeed = 720f;
        [SerializeField, Min(0)] private float gravity = 24f;
        [SerializeField, Min(0)] private float jumpHeight = 1.1f;

        private CharacterController _controller;
        private Vector2 _moveInput;
        private float _verticalVelocity;
        private bool _jumpRequested;

        public Vector2 MoveInput => _moveInput;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        // Connect the mobile joystick or gamepad adapter to this method.
        public void SetMoveInput(Vector2 input) =>
            _moveInput = Vector2.ClampMagnitude(input, 1f);

        public void RequestJump() => _jumpRequested = true;

        private void Update()
        {
            if (_controller == null || !_controller.enabled) return;

            Vector3 forward = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
                : transform.forward;
            Vector3 right = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
                : transform.right;

            Vector3 direction = forward * _moveInput.y + right * _moveInput.x;
            if (direction.sqrMagnitude > 1f) direction.Normalize();

            if (_controller.isGrounded)
            {
                if (_verticalVelocity < 0f) _verticalVelocity = -2f;
                if (_jumpRequested)
                    _verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);
            }
            _jumpRequested = false;
            _verticalVelocity -= gravity * Time.deltaTime;

            Vector3 velocity = direction * moveSpeed;
            velocity.y = _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, target, rotationSpeed * Time.deltaTime);
            }
        }

        public void SetMovementEnabled(bool enabled)
        {
            if (!enabled) _moveInput = Vector2.zero;
            this.enabled = enabled;
        }
    }
}
