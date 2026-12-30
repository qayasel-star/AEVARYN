using UnityEngine;
using UnityEngine.Events;

namespace AEVARYN.Inventory
{
    public sealed class WorldLootPickup : MonoBehaviour
    {
        [SerializeField] private string itemId;
        [SerializeField, Min(1)] private int quantity = 1;
        [SerializeField] private UnityEvent onCollected;
        [SerializeField] private bool destroyOnCollect = true;
        private bool _collected;

        public string ItemId => itemId;
        public int Quantity => quantity;

        public bool Collect()
        {
            if (_collected || string.IsNullOrWhiteSpace(itemId)) return false;
            _collected = true;
            WorldItemEvents.PublishCollected(itemId, quantity);
            onCollected?.Invoke();
            if (destroyOnCollect) Destroy(gameObject);
            return true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<AEVARYN.Player.PlayerInteractionController>() != null)
                Collect();
        }
    }

    public static class WorldItemEvents
    {
        public static event System.Action<string, int> ItemCollected;
        public static void PublishCollected(string itemId, int count) =>
            ItemCollected?.Invoke(itemId, count);
    }
}
