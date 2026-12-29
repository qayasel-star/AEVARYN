using UnityEngine;
using AEVARYN.Data;

namespace AEVARYN.World
{
    public sealed class RegionArtProfileApplier : MonoBehaviour
    {
        [SerializeField] private RegionArtProfile profile;
        [SerializeField] private Light sun;

        private Material _previousSkybox;
        private Color _previousFogColor;
        private float _previousFogDensity;
        private float _previousAmbientIntensity;
        private bool _previousFog;

        private void OnEnable()
        {
            if (profile == null) return;
            _previousSkybox = RenderSettings.skybox;
            _previousFog = RenderSettings.fog;
            _previousFogColor = RenderSettings.fogColor;
            _previousFogDensity = RenderSettings.fogDensity;
            _previousAmbientIntensity = RenderSettings.ambientIntensity;

            if (profile.Skybox != null) RenderSettings.skybox = profile.Skybox;
            RenderSettings.fog = profile.FogDensity > 0f;
            RenderSettings.fogColor = profile.FogColor;
            RenderSettings.fogDensity = profile.FogDensity;
            RenderSettings.ambientIntensity = profile.AmbientIntensity;
            DynamicGI.UpdateEnvironment();
        }

        private void OnDisable()
        {
            RenderSettings.skybox = _previousSkybox;
            RenderSettings.fog = _previousFog;
            RenderSettings.fogColor = _previousFogColor;
            RenderSettings.fogDensity = _previousFogDensity;
            RenderSettings.ambientIntensity = _previousAmbientIntensity;
            DynamicGI.UpdateEnvironment();
        }
    }
}
