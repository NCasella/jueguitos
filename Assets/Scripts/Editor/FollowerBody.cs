using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace JueguitosEditor
{
    internal static class FollowerBody
    {
        internal const string DefaultModelPath = "Assets/ASSets importados/Characters/zombie/source/character.fbx";
        internal const string ControllerPath = "Assets/Animations/Zombie/FollowerLocomotion.controller";
        internal const string VisualName = "Visual";

        private const string SourceFolderName = "source";
        private const string TexturesFolderName = "textures";
        private const string NormalSuffix = "_normal";
        private const float ControllerHeight = 1.8f;
        private const float ControllerRadius = 0.3f;

        internal static Transform GetOrCreateVisual(Transform actor, GameObject model)
        {
            var existing = SceneEdit.FindChild(actor, VisualName);
            if (existing != null && PrefabUtility.GetCorrespondingObjectFromSource(existing.gameObject) == model)
                return existing;
            if (existing != null) Undo.DestroyObjectImmediate(existing.gameObject);

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            instance.name = VisualName;
            Undo.RegisterCreatedObjectUndo(instance, "Cuerpo de seguidor");
            Undo.SetTransformParent(instance.transform, actor, "Cuerpo de seguidor");

            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;
            return instance.transform;
        }

        internal static void ConfigureController(Transform actor)
        {
            var controller = SceneEdit.GetOrAdd<CharacterController>(actor);
            Undo.RecordObject(controller, "Cuerpo de seguidor");
            controller.height = ControllerHeight;
            controller.radius = ControllerRadius;
            controller.center = Vector3.up * (ControllerHeight * 0.5f);
            controller.slopeLimit = 45f;
            controller.stepOffset = 0.3f;
        }

        internal static void ExtractEmbeddedTextures(string modelPath)
        {
            if (AssetImporter.GetAtPath(modelPath) is not ModelImporter importer) return;
            if (importer.GetExternalObjectMap().Keys.Any(slot => slot.type == typeof(Texture2D))) return;

            var folder = GetOrCreateTexturesFolder(modelPath);
            if (!importer.ExtractTextures(folder)) return;

            AssetDatabase.Refresh();
            MarkNormalMaps(folder);
            AssetDatabase.ImportAsset(modelPath, ImportAssetOptions.ForceUpdate);
        }

        private static string GetOrCreateTexturesFolder(string modelPath)
        {
            var modelFolder = Path.GetDirectoryName(modelPath).Replace('\\', '/');
            var root = Path.GetFileName(modelFolder) == SourceFolderName
                ? Path.GetDirectoryName(modelFolder).Replace('\\', '/')
                : modelFolder;

            var folder = $"{root}/{TexturesFolderName}";
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(root, TexturesFolderName);
            return folder;
        }

        private static void MarkNormalMaps(string folder)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!Path.GetFileNameWithoutExtension(path).ToLowerInvariant().EndsWith(NormalSuffix)) continue;
                if (AssetImporter.GetAtPath(path) is not TextureImporter texture) continue;
                if (texture.textureType == TextureImporterType.NormalMap) continue;

                texture.textureType = TextureImporterType.NormalMap;
                texture.SaveAndReimport();
            }
        }
    }
}
