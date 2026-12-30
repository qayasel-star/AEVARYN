using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AEVARYN.World
{
    [Serializable]
    public sealed class RegionSpawnEntry
    {
        public string contentId;
        public GameObject prefab;
        [Min(1)] public int minPlayerLevel = 1;
        [Min(1)] public int maxPlayerLevel = 20;
        [Min(0)] public int maxAlive = 3;
        [Min(0.1f)] public float spawnRadius = 8f;
        [Min(0f)] public float respawnSeconds = 20f;
        public Transform[] spawnPoints;
    }

    /// <summary>Local/offline spawn manager. Assign approved prefab assets and spawn anchors in the Inspector.</summary>
    public sealed class RegionSpawnDirector : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField, Min(1)] private int playerLevel = 1;
        [SerializeField] private RegionSpawnEntry[] entries;
        [SerializeField] private bool spawnOnStart = true;
        private readonly Dictionary<string, List<GameObject>> _alive = new Dictionary<string, List<GameObject>>();
        private readonly Dictionary<string, Coroutine> _respawns = new Dictionary<string, Coroutine>();

        private void Start()
        {
            if (spawnOnStart) RefreshSpawns();
        }

        public void SetPlayer(Transform value, int level)
        {
            player = value;
            playerLevel = Mathf.Max(1, level);
            RefreshSpawns();
        }

        public void RefreshSpawns()
        {
            if (entries == null) return;
            foreach (var entry in entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.contentId) || entry.prefab == null)
                    continue;
                if (playerLevel < entry.minPlayerLevel || playerLevel > entry.maxPlayerLevel)
                    continue;
                if (!_alive.ContainsKey(entry.contentId)) _alive.Add(entry.contentId, new List<GameObject>());
                Prune(entry.contentId);
                while (_alive[entry.contentId].Count < entry.maxAlive)
                    SpawnOne(entry);
            }
        }

        private void SpawnOne(RegionSpawnEntry entry)
        {
            Vector3 position = PickPosition(entry);
            GameObject instance = Instantiate(entry.prefab, position, Quaternion.identity, transform);
            instance.name = entry.contentId;
            _alive[entry.contentId].Add(instance);
            var brain = instance.GetComponentInChildren<AEVARYN.Creatures.CreatureBrain>();
            if (brain != null && player != null) brain.SetTarget(player);
            var health = instance.GetComponentInChildren<AEVARYN.Combat.HealthComponent>();
            if (health != null) health.Died += () => HandleDeath(entry, instance);
        }

        private Vector3 PickPosition(RegionSpawnEntry entry)
        {
            if (entry.spawnPoints != null && entry.spawnPoints.Length > 0)
            {
                var point = entry.spawnPoints[UnityEngine.Random.Range(0, entry.spawnPoints.Length)];
                if (point != null) return point.position;
            }
            Vector2 offset = UnityEngine.Random.insideUnitCircle * entry.spawnRadius;
            Vector3 center = player != null ? player.position : transform.position;
            return center + new Vector3(offset.x, 0f, offset.y);
        }

        private void HandleDeath(RegionSpawnEntry entry, GameObject instance)
        {
            if (instance != null) _alive[entry.contentId].Remove(instance);
            if (entry.respawnSeconds <= 0f) return;
            if (_respawns.ContainsKey(entry.contentId)) return;
            _respawns[entry.contentId] = StartCoroutine(RespawnAfter(entry));
        }

        private IEnumerator RespawnAfter(RegionSpawnEntry entry)
        {
            yield return new WaitForSeconds(entry.respawnSeconds);
            _respawns.Remove(entry.contentId);
            Prune(entry.contentId);
            if (_alive[entry.contentId].Count < entry.maxAlive &&
                playerLevel >= entry.minPlayerLevel && playerLevel <= entry.maxPlayerLevel)
                SpawnOne(entry);
        }

        private void Prune(string id)
        {
            if (!_alive.TryGetValue(id, out var list)) return;
            list.RemoveAll(item => item == null);
        }

        private void OnDestroy()
        {
            foreach (var routine in _respawns.Values)
                if (routine != null) StopCoroutine(routine);
            _respawns.Clear();
        }
    }
}
