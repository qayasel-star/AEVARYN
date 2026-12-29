using UnityEngine;

namespace AEVARYN.World
{
    public sealed class RegionGate : MonoBehaviour
    {
        [SerializeField] private string destinationScenarioId;
        [SerializeField, Min(1)] private int requiredLevel = 1;
        [SerializeField] private WorldSceneLoader sceneLoader;
        [SerializeField] private string destinationSceneName;

        public bool CanEnter(int playerLevel) => playerLevel >= requiredLevel;

        public bool TryEnter(int playerLevel)
        {
            if (!CanEnter(playerLevel) || sceneLoader == null ||
                string.IsNullOrWhiteSpace(destinationSceneName)) return false;
            sceneLoader.LoadScenario(destinationSceneName);
            return true;
        }

        public string DestinationScenarioId => destinationScenarioId;
        public int RequiredLevel => requiredLevel;
    }
}
