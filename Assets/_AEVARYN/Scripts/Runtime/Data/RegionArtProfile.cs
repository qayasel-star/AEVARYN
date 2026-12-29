using UnityEngine;

namespace AEVARYN.Data
{
    [CreateAssetMenu(menuName = "AEVARYN/Art/Region Art Profile", fileName = "ArtProfile_")]
    public sealed class RegionArtProfile : ScriptableObject
    {
        [SerializeField] private string profileId;
        [SerializeField] private string regionContentId;
        [Header("Palette")]
        [SerializeField] private Color primaryStone = new Color(0.78f, 0.76f, 0.68f);
        [SerializeField] private Color royalBlue = new Color(0.10f, 0.22f, 0.42f);
        [SerializeField] private Color royalGold = new Color(0.72f, 0.53f, 0.20f);
        [SerializeField] private Color foliageGreen = new Color(0.20f, 0.36f, 0.20f);
        [SerializeField] private Color magicAccent = new Color(0.30f, 0.72f, 0.88f);
        [Header("Environment")]
        [SerializeField, Range(0f, 2f)] private float ambientIntensity = 1f;
        [SerializeField, Range(0f, 1f)] private float fogDensity = 0.015f;
        [SerializeField] private Color fogColor = new Color(0.55f, 0.64f, 0.66f);
        [SerializeField] private Material skybox;
        [SerializeField] private GameObject environmentVfxPrefab;
        [Header("Architecture and materials")]
        [TextArea(3, 7)] [SerializeField] private string architectureRules;
        [TextArea(3, 7)] [SerializeField] private string materialRules;
        [TextArea(3, 7)] [SerializeField] private string lightingRules;

        public string ProfileId => profileId;
        public string RegionContentId => regionContentId;
        public Color PrimaryStone => primaryStone;
        public Color RoyalBlue => royalBlue;
        public Color RoyalGold => royalGold;
        public Color FoliageGreen => foliageGreen;
        public Color MagicAccent => magicAccent;
        public float AmbientIntensity => ambientIntensity;
        public float FogDensity => fogDensity;
        public Color FogColor => fogColor;
        public Material Skybox => skybox;
        public GameObject EnvironmentVfxPrefab => environmentVfxPrefab;
        public string ArchitectureRules => architectureRules;
        public string MaterialRules => materialRules;
        public string LightingRules => lightingRules;
    }
}
