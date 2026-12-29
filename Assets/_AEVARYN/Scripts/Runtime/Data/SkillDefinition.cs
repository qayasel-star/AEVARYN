using UnityEngine;

namespace AEVARYN.Data
{
    public enum SkillSchool { Physical, Fire, Ice, Lightning, Poison, Holy, Shadow, Arcane }
    public enum SkillTargeting { Self, SingleTarget, Area, Directional, GroundPoint }

    [CreateAssetMenu(menuName = "AEVARYN/Skills/Skill Definition", fileName = "Skill_")]
    public sealed class SkillDefinition : ScriptableObject
    {
        [SerializeField] private string contentId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField] private SkillSchool school;
        [SerializeField] private SkillTargeting targeting;
        [SerializeField, Min(0)] private float power;
        [SerializeField, Min(0)] private float cooldownSeconds;
        [SerializeField, Min(0)] private float energyCost;
        [SerializeField, Min(0)] private float range;
        [SerializeField] private GameObject visualPrefab;
        [SerializeField] private Sprite icon;

        public string ContentId => contentId;
        public string DisplayName => displayName;
        public string Description => description;
        public SkillSchool School => school;
        public SkillTargeting Targeting => targeting;
        public float Power => Mathf.Max(0, power);
        public float CooldownSeconds => Mathf.Max(0, cooldownSeconds);
        public float EnergyCost => Mathf.Max(0, energyCost);
        public float Range => Mathf.Max(0, range);
        public GameObject VisualPrefab => visualPrefab;
        public Sprite Icon => icon;
    }
}
