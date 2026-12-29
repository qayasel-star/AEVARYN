using UnityEngine;

namespace AEVARYN.Data
{
    public enum RegionId { Valtherion, Sylvaran, Nordhalla, Umbrafell, Ignaroth, Aetherion }

    [CreateAssetMenu(menuName = "AEVARYN/World/Region Definition", fileName = "Region_")]
    public sealed class RegionDefinition : ScriptableObject
    {
        [SerializeField] private RegionId regionId;
        [SerializeField] private string contentId;
        [SerializeField] private string displayName;
        [SerializeField] private int minimumLevel = 1;
        [SerializeField] private int maximumLevel = 20;
        [SerializeField, TextArea] private string artDirection;
        [SerializeField] private ScenarioDefinition[] scenarios;

        public RegionId Id => regionId;
        public string ContentId => contentId;
        public string DisplayName => displayName;
        public int MinimumLevel => minimumLevel;
        public int MaximumLevel => maximumLevel;
        public string ArtDirection => artDirection;
        public ScenarioDefinition[] Scenarios => scenarios;
    }

    [CreateAssetMenu(menuName = "AEVARYN/World/Scenario Definition", fileName = "Scenario_")]
    public sealed class ScenarioDefinition : ScriptableObject
    {
        [SerializeField] private string contentId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string visualBrief;
        [SerializeField] private string sceneAddress;
        [SerializeField] private bool isDungeon;
        [SerializeField] private Vector3 playerEntryPoint;

        public string ContentId => contentId;
        public string DisplayName => displayName;
        public string VisualBrief => visualBrief;
        public string SceneAddress => sceneAddress;
        public bool IsDungeon => isDungeon;
        public Vector3 PlayerEntryPoint => playerEntryPoint;
    }
}
