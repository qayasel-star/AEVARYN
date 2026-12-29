using UnityEngine;

namespace AEVARYN.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PrototypePlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float turnSpeed = 14f;
        private CharacterController _controller;
        private Vector2 _touchMove;
        private float _verticalVelocity;
        private int _moveFinger = -1;
        private int _lookFinger = -1;
        private Vector2 _lookDelta;

        public Vector2 LookDelta => _lookDelta;

        private void Awake() => _controller = GetComponent<CharacterController>();

        private void Update()
        {
            Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (move.sqrMagnitude > 1f) move.Normalize();
            _lookDelta = Vector2.zero;

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Began)
                {
                    if (touch.position.x < Screen.width * 0.48f && _moveFinger == -1)
                        _moveFinger = touch.fingerId;
                    else if (_lookFinger == -1)
                        _lookFinger = touch.fingerId;
                }

                if (touch.fingerId == _moveFinger)
                {
                    Vector2 origin = new Vector2(Screen.width * 0.20f, Screen.height * 0.18f);
                    Vector2 delta = (touch.position - origin) / (Screen.height * 0.13f);
                    _touchMove = Vector2.ClampMagnitude(delta, 1f);
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    { _moveFinger = -1; _touchMove = Vector2.zero; }
                }
                else if (touch.fingerId == _lookFinger)
                {
                    if (touch.phase == TouchPhase.Moved) _lookDelta += touch.deltaPosition;
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                        _lookFinger = -1;
                }
            }

            if (Input.touchCount > 0) move = _touchMove;
            Vector3 direction = transform.forward * move.y + transform.right * move.x;
            if (direction.sqrMagnitude > 1f) direction.Normalize();

            if (_controller.isGrounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
            _verticalVelocity += gravity * Time.deltaTime;
            Vector3 velocity = direction * moveSpeed;
            velocity.y = _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);

            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }
    }
}
