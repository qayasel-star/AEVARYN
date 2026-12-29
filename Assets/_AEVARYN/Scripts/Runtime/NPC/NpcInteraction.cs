using System;
using UnityEngine;
using AEVARYN.Data;

namespace AEVARYN.NPC
{
    public interface INpcService
    {
        void Interact(NpcDefinition definition, Transform player);
    }

    public sealed class NpcInteraction : MonoBehaviour
    {
        [SerializeField] private NpcDefinition definition;
        [SerializeField, Min(0.5f)] private float interactionRadius = 3f;
        public NpcDefinition Definition => definition;
        public event Action<NpcDefinition> InteractionRequested;

        public bool CanInteract(Transform player)
        {
            if (player == null || definition == null) return false;
            return (player.position - transform.position).sqrMagnitude <= interactionRadius * interactionRadius;
        }

        public bool TryInteract(Transform player)
        {
            if (!CanInteract(player)) return false;
            InteractionRequested?.Invoke(definition);
            return true;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.95f, 0.75f, 0.25f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
        }
#endif
    }
}
