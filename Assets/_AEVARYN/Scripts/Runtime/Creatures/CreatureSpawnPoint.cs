using UnityEngine;
using AEVARYN.Data;

namespace AEVARYN.Creatures
{
    public sealed class CreatureSpawnPoint : MonoBehaviour
    {
        [SerializeField] private CreatureDefinition creature;
        [SerializeField, Min(0)] private int spawnLevel = 1;
        [SerializeField, Min(0)] private float respawnSeconds = 45f;
        [SerializeField] private Transform spawnTransform;
        [SerializeField] private bool spawnOnStart = true;

        private GameObject _instance;
        private float _respawnAt;

        public CreatureDefinition Creature => creature;
        public int SpawnLevel => spawnLevel;

        private void Start()
        {
            if (spawnOnStart) TrySpawn();
        }

        private void Update()
        {
            if (_instance == null && _respawnAt > 0f && Time.time >= _respawnAt)
                TrySpawn();
        }

        public bool TrySpawn()
        {
            if (_instance != null || creature == null || creature.VisualPrefab == null) return false;
            Transform point = spawnTransform != null ? spawnTransform : transform;
            _instance = Instantiate(creature.VisualPrefab, point.position, point.rotation);
            var brain = _instance.GetComponent<CreatureBrain>();
            if (brain != null) brain.enabled = true;
            var health = _instance.GetComponent<AEVARYN.Combat.HealthComponent>();
            if (health != null) health.Died += HandleDeath;
            _respawnAt = 0f;
            return true;
        }

        private void HandleDeath()
        {
            if (_instance != null)
            {
                var health = _instance.GetComponent<AEVARYN.Combat.HealthComponent>();
                if (health != null) health.Died -= HandleDeath;
                Destroy(_instance);
                _instance = null;
            }
            _respawnAt = Time.time + respawnSeconds;
        }
    }
}
