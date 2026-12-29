using UnityEngine;

namespace AEVARYN.Player
{
    public sealed class ThirdPersonCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);
        [SerializeField, Min(0.1f)] private float distance = 4.5f;
        [SerializeField, Min(0.1f)] private float followSharpness = 12f;
        [SerializeField, Range(-20f, 80f)] private float pitch = 15f;
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField, Min(0.05f)] private float collisionRadius = 0.2f;

        private float _yaw;

        public void SetTarget(Transform value) => target = value;
        public void AddLookInput(Vector2 delta, float sensitivity)
        {
            _yaw += delta.x * sensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * sensitivity, -20f, 80f);
        }

        private void LateUpdate()
        {
            if (target == null) return;
            Quaternion rotation = Quaternion.Euler(pitch, _yaw, 0f);
            Vector3 focus = target.position + targetOffset;
            Vector3 desired = focus - rotation * Vector3.forward * distance;
            Vector3 direction = desired - focus;
            float actualDistance = distance;

            if (Physics.SphereCast(focus, collisionRadius, direction.normalized,
                    out RaycastHit hit, distance, collisionMask, QueryTriggerInteraction.Ignore))
                actualDistance = Mathf.Max(0.35f, hit.distance - collisionRadius);

            Vector3 position = focus - rotation * Vector3.forward * actualDistance;
            float t = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, position, t);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, t);
        }
    }
}
