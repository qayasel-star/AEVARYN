#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace AEVARYN.EditorTools
{
    /// <summary>
    /// Production-readiness audit for imported Valtherion character prefabs.
    /// This validates imported assets; it does not generate or replace final art.
    /// </summary>
    public static class ValtherionCharacterAssetValidator
    {
        private const string CreatureRoot = "Assets/_AEVARYN/Art/Creatures/Valtherion";
        private const string NpcRoot = "Assets/_AEVARYN/Art/NPC/Valtherion";

        private sealed class Result
        {
            public int Checked;
            public int Passed;
            public readonly List<string> Errors = new List<string>();
            public readonly List<string> Warnings = new List<string>();
        }

        [MenuItem("AEVARYN/Validation/Validate Valtherion Character Assets")]
        public static void ValidateAll()
        {
            var creatures = ValidateFolder(CreatureRoot, "MON_VAL_", 27);
            var npcs = ValidateFolder(NpcRoot, "NPC_VAL_", 20);

            var report = new StringBuilder();
            report.AppendLine("AEVARYN — VALTHERION CHARACTER ASSET REPORT");
            Append(report, "Creatures", creatures);
            Append(report, "NPC", npcs);
            report.AppendLine("NOTE: A PASS means prefab structure is valid, not that art direction, animation quality, or gameplay has been artistically approved.");
            Debug.Log(report.ToString());
            EditorUtility.DisplayDialog("Valtherion character validation",
                $"Creatures: {creatures.Passed}/{creatures.Checked} structurally valid\nNPC: {npcs.Passed}/{npcs.Checked} structurally valid\nSee Console for details.",
                "OK");
        }

        private static Result ValidateFolder(string folder, string prefix, int expected)
        {
            var result = new Result();
            for (int i = 1; i <= expected; i++)
            {
                string id = prefix + i.ToString("000");
                string path = folder + "/" + id + ".prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null)
                {
                    result.Errors.Add(path + " — prefab missing.");
                    continue;
                }

                result.Checked++;
                var issues = ValidatePrefab(path);
                if (issues.Item1.Count == 0) result.Passed++;
                result.Errors.AddRange(issues.Item1);
                result.Warnings.AddRange(issues.Item2);
            }
            return result;
        }

        private static Tuple<List<string>, List<string>> ValidatePrefab(string path)
        {
            var errors = new List<string>();
            var warnings = new List<string>();
            GameObject root = null;
            try
            {
                root = PrefabUtility.LoadPrefabContents(path);
                if (root == null)
                {
                    errors.Add(path + " — could not load prefab contents.");
                    return Tuple.Create(errors, warnings);
                }

                var renderers = root.GetComponentsInChildren<Renderer>(true);
                if (renderers.Length == 0) errors.Add(path + " — no Renderer found.");

                int materialSlots = 0;
                foreach (var renderer in renderers)
                {
                    if (renderer.bounds.size.sqrMagnitude < 0.0001f)
                        warnings.Add(path + " — renderer has near-zero bounds: " + renderer.name);
                    foreach (var material in renderer.sharedMaterials)
                    {
                        materialSlots++;
                        if (material == null)
                            errors.Add(path + " — missing material on renderer: " + renderer.name);
                    }
                }
                if (materialSlots == 0) errors.Add(path + " — no material slots found.");

                if (root.GetComponentInChildren<Animator>(true) == null)
                    errors.Add(path + " — Animator missing.");
                else
                {
                    var animators = root.GetComponentsInChildren<Animator>(true);
                    foreach (var animator in animators)
                    {
                        if (animator.avatar == null)
                            errors.Add(path + " — Animator has no Avatar: " + animator.name);
                        if (animator.runtimeAnimatorController == null)
                            warnings.Add(path + " — Animator Controller not assigned: " + animator.name);
                    }
                }

                if (root.GetComponentInChildren<Collider>(true) == null)
                    errors.Add(path + " — no Collider found.");
                if (root.GetComponentInChildren<LODGroup>(true) == null)
                    warnings.Add(path + " — no LODGroup; review mobile performance.");
                if (root.transform.localScale.x <= 0f ||
                    root.transform.localScale.y <= 0f ||
                    root.transform.localScale.z <= 0f)
                    errors.Add(path + " — root scale must be positive.");

                var filters = root.GetComponentsInChildren<MeshFilter>(true);
                foreach (var filter in filters)
                    if (filter.sharedMesh == null)
                        errors.Add(path + " — MeshFilter has no mesh: " + filter.name);

                var skinned = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                foreach (var skin in skinned)
                {
                    if (skin.sharedMesh == null)
                        errors.Add(path + " — SkinnedMeshRenderer has no mesh: " + skin.name);
                    if (skin.rootBone == null)
                        errors.Add(path + " — SkinnedMeshRenderer has no root bone: " + skin.name);
                }
            }
            catch (Exception exception)
            {
                errors.Add(path + " — validation exception: " + exception.Message);
            }
            finally
            {
                if (root != null) PrefabUtility.UnloadPrefabContents(root);
            }
            return Tuple.Create(errors, warnings);
        }

        private static void Append(StringBuilder report, string label, Result result)
        {
            report.AppendLine($"{label}: {result.Passed}/{result.Checked} valid; {result.Errors.Count} errors; {result.Warnings.Count} warnings.");
            foreach (var error in result.Errors) report.AppendLine("ERROR: " + error);
            foreach (var warning in result.Warnings) report.AppendLine("WARN: " + warning);
        }
    }
}
#endif
