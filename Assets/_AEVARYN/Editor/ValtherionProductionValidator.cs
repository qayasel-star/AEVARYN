#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using AEVARYN.World;

namespace AEVARYN.EditorTools
{
    public static class ValtherionProductionValidator
    {
        private const string Root = "Assets/_AEVARYN";

        [MenuItem("AEVARYN/Validation/Validate Valtherion Production")]
        public static void Validate()
        {
            var report = new StringBuilder();
            bool catalogValid = ValtherionRegionCatalog.Validate(out string catalogError);
            report.AppendLine("AEVARYN — VALTHERION PRODUCTION VALIDATION");
            report.AppendLine(catalogValid ? "PASS: Catalog IDs and counts." : "FAIL: " + catalogError);

            int existingScenes = 0;
            int existingPrefabs = 0;
            var missingScenes = new List<string>();
            var missingCreaturePrefabs = new List<string>();
            var missingNpcPrefabs = new List<string>();

            foreach (var scenario in ValtherionRegionCatalog.Scenarios)
            {
                string scenePath = $"{Root}/Scenes/Regions/Valtherion/{scenario.SceneKey}.unity";
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null) existingScenes++;
                else missingScenes.Add(scenePath);
            }

            foreach (var id in ValtherionRegionCatalog.CreatureIds)
            {
                string path = $"{Root}/Art/Creatures/Valtherion/{id}.prefab";
                if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) existingPrefabs++;
                else missingCreaturePrefabs.Add(path);
            }

            foreach (var id in ValtherionRegionCatalog.NpcIds)
            {
                string path = $"{Root}/Art/NPC/Valtherion/{id}.prefab";
                if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) missingNpcPrefabs.Add(path);
            }

            report.AppendLine($"Scenes present: {existingScenes}/8");
            report.AppendLine($"Creature prefabs present: {existingPrefabs}/27");
            report.AppendLine($"NPC prefabs present: {20 - missingNpcPrefabs.Count}/20");
            report.AppendLine("Missing scene assets:");
            foreach (var path in missingScenes) report.AppendLine("  - " + path);
            report.AppendLine("Missing creature prefabs:");
            foreach (var path in missingCreaturePrefabs) report.AppendLine("  - " + path);
            report.AppendLine("Missing NPC prefabs:");
            foreach (var path in missingNpcPrefabs) report.AppendLine("  - " + path);

            bool complete = catalogValid && missingScenes.Count == 0 &&
                missingCreaturePrefabs.Count == 0 && missingNpcPrefabs.Count == 0;
            report.AppendLine(complete
                ? "REGION CONTENT CHECK: PASS"
                : "REGION CONTENT CHECK: INCOMPLETE — do not mark Valtherion playable or build release APK.");

            Debug.Log(report.ToString());
            EditorUtility.DisplayDialog("Valtherion validation",
                complete ? "Catalog, scenes and character prefabs are present." :
                "Catalog check completed. Missing production assets are listed in the Console. Valtherion is not yet complete.",
                "OK");
        }
    }
}
#endif
