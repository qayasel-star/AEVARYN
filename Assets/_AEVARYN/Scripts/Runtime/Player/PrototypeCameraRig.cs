using UnityEngine;

namespace AEVARYN.Player
{
    public sealed class PrototypeCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private PrototypePlayerController inputSource;
        [SerializeField] private float distance = 6.5f;
        [SerializeField] private float height = 2.2f;
        [SerializeField] private float sensitivity = 0.12f;
        [SerializeField] private float pitch = 15f;
        private float _yaw;

        public void SetTarget(Transform value, PrototypePlayerController controller)
        {
            target = value;
            inputSource = controller;
            _yaw = value != null ? value.eulerAngles.y : 0f;
        }

        private void LateUpdate()
        {
            if (target == null) return;
            Vector2 look = inputSource != null ? inputSource.LookDelta : Vector2.zero;
            if (Input.GetMouseButton(1))
                look += new Vector2(Input.GetAxis("Mouse X") * 10f, Input.GetAxis("Mouse Y") * 10f);
            _yaw += look.x * sensitivity;
            pitch = Mathf.Clamp(pitch - look.y * sensitivity, -5f, 55f);
            Quaternion rotation = Quaternion.Euler(pitch, _yaw, 0f);
            Vector3 focus = target.position + Vector3.up * height;
            transform.position = focus - rotation * Vector3.forward * distance;
            transform.rotation = rotation;
        }
    }
}
