using System;
using UnityEngine;

namespace AEVARYN.World
{
    [Serializable]
    public sealed class ScenarioRecord
    {
        public string Id;
        public string Name;
        public string SceneKey;
        [TextArea(2, 5)] public string VisualBrief;
        public bool IsDungeon;
        public int RecommendedLevel;
    }

    [Serializable]
    public sealed class NpcRecord
    {
        public string Id;
        public string Name;
        public string Role;
        [TextArea(2, 4)] public string VisualBrief;
        public string DialogueSetId;
    }

    [Serializable]
    public sealed class CreatureRecord
    {
        public string Id;
        public string Name;
        public string Family;
        public string Rank;
        [TextArea(2, 4)] public string SilhouetteBrief;
        [TextArea(2, 4)] public string BehaviorBrief;
    }

    [Serializable]
    public sealed class BossEncounterRecord
    {
        public string BossId;
        public string Name;
        public string ArenaScenarioId;
        public int RecommendedLevel;
        [TextArea(2, 4)] public string ArenaVisualBrief;
        [TextArea(2, 4)] public string EncounterBrief;
    }
}
