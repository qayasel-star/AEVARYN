using UnityEngine;

namespace AEVARYN.Player
{
    public interface IWorldInteractable
    {
        string InteractionPrompt { get; }
        void Interact(GameObject interactor);
    }

    public sealed class PlayerInteractionController : MonoBehaviour
    {
        [SerializeField] private float interactionRange = 3f;
        [SerializeField] private LayerMask interactionLayers = ~0;
        private IWorldInteractable _current;
        private Component _currentComponent;

        public string CurrentPrompt => _current != null ? _current.InteractionPrompt : string.Empty;

        private void Update()
        {
            _current = null;
            _currentComponent = null;
            Collider[] hits = Physics.OverlapSphere(transform.position, interactionRange,
                interactionLayers, QueryTriggerInteraction.Collide);
            float best = float.MaxValue;
            foreach (var hit in hits)
            {
                if (hit.transform.IsChildOf(transform)) continue;
                var behaviours = hit.GetComponentsInParent<MonoBehaviour>();
                foreach (var behaviour in behaviours)
                {
                    if (!(behaviour is IWorldInteractable interactable)) continue;
                    float distance = (hit.ClosestPoint(transform.position) - transform.position).sqrMagnitude;
                    if (distance >= best) continue;
                    best = distance;
                    _current = interactable;
                    _currentComponent = behaviour;
                }
            }
            if (Input.GetKeyDown(KeyCode.E)) Interact();
        }

        public bool Interact()
        {
            if (_current == null || _currentComponent == null) return false;
            _current.Interact(gameObject);
            return true;
        }
    }
}
