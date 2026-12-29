using UnityEngine;

namespace AEVARYN.Data
{
    public enum CreatureRank { Normal, Elite, Rare, Boss }
    public enum CreatureFamily { Beast, Humanoid, Undead, Elemental, Plant, Arachnid, Dragon, Celestial, Infernal, Construct }

    [CreateAssetMenu(menuName = "AEVARYN/Creatures/Creature Definition", fileName = "Creature_")]
    public sealed class CreatureDefinition : ScriptableObject
    {
        [SerializeField] private string contentId;
        [SerializeField] private string displayName;
        [SerializeField] private CreatureFamily family;
        [SerializeField] private CreatureRank rank;
        [SerializeField, Min(0)] private float health;
        [SerializeField, Min(0)] private float attack;
        [SerializeField, Min(0)] private float defense;
        [SerializeField, Min(0)] private float detectionRange;
        [SerializeField, Min(0)] private float pursuitRange;
        [SerializeField, TextArea] private string silhouetteAndAnatomy;
        [SerializeField, TextArea] private string combatBehavior;
        [SerializeField] private GameObject visualPrefab;

        public string ContentId => contentId;
        public string DisplayName => displayName;
        public CreatureFamily Family => family;
        public CreatureRank Rank => rank;
        public float Health => Mathf.Max(0, health);
        public float Attack => Mathf.Max(0, attack);
        public float Defense => Mathf.Max(0, defense);
        public float DetectionRange => Mathf.Max(0, detectionRange);
        public float PursuitRange => Mathf.Max(0, pursuitRange);
        public string SilhouetteAndAnatomy => silhouetteAndAnatomy;
        public string CombatBehavior => combatBehavior;
        public GameObject VisualPrefab => visualPrefab;
    }
}
