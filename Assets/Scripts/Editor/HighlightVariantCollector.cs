using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace JueguitosEditor
{
    public class HighlightVariantCollector : IPreprocessBuildWithReport
    {
        private const string EmissionKeyword = "_EMISSION";
        private const string EmissionColor = "_EmissionColor";
        private const string EmissionMap = "_EmissionMap";
        private const string Folder = "Assets/ScriptableObjectsData/Rendering";
        private const string CollectionPath = Folder + "/HighlightEmissionVariants.shadervariants";

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report) => Collect();

        [MenuItem("Tools/Highlight/Collect Emission Variants")]
        private static void Collect()
        {
            var collection = LoadOrCreateCollection();
            collection.Clear();

            foreach (var material in BuildMaterials())
            {
                var keywords = material.shaderKeywords.Append(EmissionKeyword).Distinct().ToArray();
                try
                {
                    collection.Add(new ShaderVariantCollection.ShaderVariant(material.shader, PassType.ScriptableRenderPipeline, keywords));
                }
                catch (ArgumentException)
                {
                    Debug.LogWarning($"{nameof(HighlightVariantCollector)}: skipped '{material.name}' ({material.shader.name}).", material);
                }
            }

            EditorUtility.SetDirty(collection);
            AssetDatabase.SaveAssets();

            Debug.Log($"{nameof(HighlightVariantCollector)}: {collection.variantCount} emission variants in '{CollectionPath}'.", collection);
            if (!IsPreloaded(collection))
                Debug.LogWarning($"{nameof(HighlightVariantCollector)}: add '{CollectionPath}' to Project Settings > Graphics > Preloaded Shaders, " +
                                 "or highlights will not glow in builds.", collection);
        }

        private static Material[] BuildMaterials()
        {
            var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();

            return AssetDatabase.GetDependencies(scenes, true)
                                .Where(path => path.EndsWith(".mat", StringComparison.OrdinalIgnoreCase))
                                .Select(AssetDatabase.LoadAssetAtPath<Material>)
                                .Where(material => material != null && material.shader != null)
                                .Where(material => material.HasProperty(EmissionColor) && material.HasProperty(EmissionMap))
                                .ToArray();
        }

        private static ShaderVariantCollection LoadOrCreateCollection()
        {
            var existing = AssetDatabase.LoadAssetAtPath<ShaderVariantCollection>(CollectionPath);
            if (existing != null) return existing;

            if (!AssetDatabase.IsValidFolder(Folder))
                AssetDatabase.CreateFolder("Assets/ScriptableObjectsData", "Rendering");

            var created = new ShaderVariantCollection();
            AssetDatabase.CreateAsset(created, CollectionPath);
            return created;
        }

        private static bool IsPreloaded(ShaderVariantCollection collection)
        {
            var settings = new SerializedObject(GraphicsSettings.GetGraphicsSettings());
            var preloaded = settings.FindProperty("m_PreloadedShaders");
            if (preloaded == null) return false;

            for (var i = 0; i < preloaded.arraySize; i++)
                if (preloaded.GetArrayElementAtIndex(i).objectReferenceValue == collection) return true;

            return false;
        }
    }
}
