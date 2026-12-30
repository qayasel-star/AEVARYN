using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AEVARYN.Editor
{
    public static class ValtherionVfxTexturePrefabBuilder
    {
        private const string SourceFolder = "Assets/_AEVARYN/Art/VFX/Valtherion/Textures";
        private const string MaterialFolder = "Assets/_AEVARYN/Art/VFX/Valtherion/Materials";
        private const string PrefabFolder = "Assets/_AEVARYN/Prefabs/VFX/Valtherion";

        [MenuItem("AEVARYN/Valtherion/Build Texture-Based VFX Prefabs")]
        public static void Build()
        {
            if (!AssetDatabase.IsValidFolder(SourceFolder))
            {
                Debug.LogError("VFX textures not found. Copy the Visual Pack Textures folder to " + SourceFolder);
                return;
            }

            EnsureFolder("Assets/_AEVARYN/Art/VFX/Valtherion", "Materials");
            EnsureFolder("Assets/_AEVARYN/Prefabs/VFX", "Valtherion");

            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { SourceFolder });
            int built = 0;
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                importer.textureType = TextureImporterType.Default;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Compressed;
                importer.SaveAndReimport();

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (texture == null) continue;

                var materialPath = MaterialFolder + "/" + texture.name + "_Particle.mat";
                var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
                if (shader == null)
                {
                    Debug.LogError("No compatible particle shader found for " + texture.name);
                    continue;
                }

                var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                if (material == null)
                {
                    material = new Material(shader);
                    AssetDatabase.CreateAsset(material, materialPath);
                }
                SetTexture(material, texture);
                SetBlend(material);

                var root = new GameObject(texture.name);
                var particles = root.AddComponent<ParticleSystem>();
                var main = particles.main;
                main.duration = 0.8f;
                main.loop = false;
                main.startLifetime = new ParticleSystem.MinMaxCurve(0.65f, 1.1f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.35f);
                main.startSize = new ParticleSystem.MinMaxCurve(1.2f, 2.2f);
                main.maxParticles = 12;
                main.simulationSpace = ParticleSystemSimulationSpace.Local;
                main.playOnAwake = true;

                var emission = particles.emission;
                emission.rateOverTime = 0;
                emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1, 3) });

                var shape = particles.shape;
                shape.enabled = true;
                shape.shapeType = ParticleSystemShapeType.Circle;
                shape.radius = 0.12f;

                var renderer = root.GetComponent<ParticleSystemRenderer>();
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
                renderer.material = material;
                renderer.alignment = ParticleSystemRenderSpace.View;

                var prefabPath = PrefabFolder + "/" + texture.name + ".prefab";
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                Object.DestroyImmediate(root);
                built++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Valtherion texture VFX prefabs created: " + built);
        }

        private static void SetTexture(Material material, Texture2D texture)
        {
            if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
            if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
            EditorUtility.SetDirty(material);
        }

        private static void SetBlend(Material material)
        {
            if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
            if (material.HasProperty("_Blend")) material.SetFloat("_Blend", 0f);
            if (material.HasProperty("_ZWrite")) material.SetFloat("_ZWrite", 0f);
            material.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(material);
        }

        private static void EnsureFolder(string parent, string child)
        {
            var path = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(parent, child);
        }
    }
}