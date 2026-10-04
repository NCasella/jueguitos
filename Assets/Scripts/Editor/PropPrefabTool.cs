using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JueguitosEditor
{
    public static class PropPrefabTool
    {
        private const string PrefabParentFolder = "Assets/Prefabs";
        private const string PrefabFolderName = "Props";
        private const string PrefabFolder = PrefabParentFolder + "/" + PrefabFolderName;
        private const string MaterialFolderName = "materials";
        private const string MaterialSuffix = "_Mat";
        private const string LitShaderName = "Universal Render Pipeline/Lit";
        private const string PacksFolder = "Assets/ASSets importados/Props";
        private const string TexturesFolderName = "textures";

        [MenuItem("Tools/Jueguitos/Props/Texturizar todos los props", false, 44)]
        private static void TexturizeAllPacks()
        {
            var texturized = 0;
            foreach (var pack in AssetDatabase.GetSubFolders(PacksFolder))
            {
                var models = FindAssets<GameObject>("t:Model", pack).Where(IsModel).ToArray();
                if (models.Length != 1)
                {
                    Debug.LogWarning($"[Prop] '{pack}' tiene {models.Length} modelos: lo salteo. " +
                                     "Deja un solo .fbx dentro de la carpeta del paquete.");
                    continue;
                }

                var textures = FindAssets<Texture2D>("t:Texture2D", $"{pack}/{TexturesFolderName}");
                if (Texturize(models[0], textures) != null) texturized++;
            }

            Debug.Log($"[Prop] Texturizados {texturized} props de '{PacksFolder}'.");
        }

        [MenuItem("Tools/Jueguitos/Props/Texturizar modelo seleccionado", false, 45)]
        private static void TexturizeSelection()
        {
            var models = Selection.GetFiltered<GameObject>(SelectionMode.DeepAssets).Where(IsModel).ToArray();
            if (models.Length != 1)
            {
                Debug.LogError("[Prop] Selecciona en el Project la carpeta de un paquete (con su .fbx y su " +
                               $"carpeta '{TexturesFolderName}'). Encontre {models.Length} modelos.");
                return;
            }

            var prefab = Texturize(models[0], Selection.GetFiltered<Texture2D>(SelectionMode.DeepAssets));
            if (prefab == null) return;

            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
        }

        private static GameObject Texturize(GameObject model, Texture2D[] textures)
        {
            var material = LoadOrCreateMaterial(model, textures);
            if (material == null) return null;

            if (textures.Length > 0) PbrTextureWireTool.Wire(new[] { material }, textures);
            else Debug.LogWarning($"[Prop] '{model.name}' no tiene texturas: '{material.name}' queda liso.", material);

            RemapModelMaterials(model, material);
            var prefab = GetOrCreatePrefab(model);

            Debug.Log($"[Prop] '{model.name}' usa '{material.name}' en todas sus copias. " +
                      $"Prefab: '{AssetDatabase.GetAssetPath(prefab)}'.", prefab);
            return prefab;
        }

        private static bool IsModel(GameObject asset) =>
            AssetDatabase.IsMainAsset(asset) && PrefabUtility.GetPrefabAssetType(asset) == PrefabAssetType.Model;

        private static T[] FindAssets<T>(string filter, string folder) where T : Object =>
            AssetDatabase.IsValidFolder(folder)
                ? AssetDatabase.FindAssets(filter, new[] { folder })
                    .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                    .Where(asset => asset != null)
                    .ToArray()
                : Array.Empty<T>();

        private static Material LoadOrCreateMaterial(GameObject model, Texture2D[] textures)
        {
            var parent = MaterialParentFolder(model, textures);
            var folder = $"{parent}/{MaterialFolderName}";
            var path = $"{folder}/{model.name}{MaterialSuffix}.mat";

            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            var shader = Shader.Find(LitShaderName);
            if (shader == null)
            {
                Debug.LogError($"[Prop] No encontre el shader '{LitShaderName}'.");
                return null;
            }

            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder(parent, MaterialFolderName);

            var material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static string MaterialParentFolder(GameObject model, Texture2D[] textures) =>
            textures.Length > 0
                ? ParentFolder(ParentFolder(AssetDatabase.GetAssetPath(textures[0])))
                : ParentFolder(AssetDatabase.GetAssetPath(model));

        private static string ParentFolder(string path) => Path.GetDirectoryName(path).Replace('\\', '/');

        private static void RemapModelMaterials(GameObject model, Material material)
        {
            var modelPath = AssetDatabase.GetAssetPath(model);
            if (AssetImporter.GetAtPath(modelPath) is not ModelImporter importer) return;

            var remaps = importer.GetExternalObjectMap();
            var embedded = AssetDatabase.LoadAllAssetsAtPath(modelPath)
                .OfType<Material>()
                .Select(embeddedMaterial => new AssetImporter.SourceAssetIdentifier(embeddedMaterial));
            var alreadyRemapped = remaps.Keys.Where(slot => slot.type == typeof(Material));

            var slots = embedded.Concat(alreadyRemapped).Distinct().ToArray();
            if (slots.All(slot => remaps.TryGetValue(slot, out var current) && current == material)) return;

            foreach (var slot in slots)
                importer.AddRemap(slot, material);

            importer.SaveAndReimport();
        }

        private static GameObject GetOrCreatePrefab(GameObject model)
        {
            var prefabPath = $"{PrefabFolder}/{model.name}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (existing != null) return existing;

            if (!AssetDatabase.IsValidFolder(PrefabFolder))
                AssetDatabase.CreateFolder(PrefabParentFolder, PrefabFolderName);

            var stage = EditorSceneManager.NewPreviewScene();
            try
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(model, stage);
                FitBoxCollider(instance);
                return PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(stage);
            }
        }

        private static void FitBoxCollider(GameObject instance)
        {
            if (instance.GetComponentInChildren<Collider>() != null) return;

            var renderers = instance.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;

            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers.Skip(1))
                bounds.Encapsulate(renderer.bounds);

            var root = instance.transform;
            var scale = root.lossyScale;
            var collider = instance.AddComponent<BoxCollider>();
            collider.center = root.InverseTransformPoint(bounds.center);
            collider.size = new Vector3(bounds.size.x / Mathf.Abs(scale.x),
                                        bounds.size.y / Mathf.Abs(scale.y),
                                        bounds.size.z / Mathf.Abs(scale.z));
        }
    }
}
