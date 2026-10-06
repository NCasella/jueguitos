using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Inventory.Items;
namespace JueguitosEditor
{
    public static class ItemThumbnailBaker
    {
        private const string OutputFolder = "Assets/Textures/ItemThumbnails";
        private const int MaxWaitFrames = 300;

        private static Queue<Item> _pending;
        private static int _waited;

        [MenuItem("Tools/Inventory/Bake Thumbnails For Selected Items")]
        private static void BakeSelected()
        {
            var items = Selection.GetFiltered<Item>(SelectionMode.Assets);
            if (items.Length == 0)
            {
                Debug.LogWarning("Select one or more Item assets in the Project window first.");
                return;
            }

            if (!Directory.Exists(OutputFolder)) Directory.CreateDirectory(OutputFolder);

            _pending = new Queue<Item>(items);
            _waited = 0;

            EditorApplication.update -= Process;
            EditorApplication.update += Process;
        }

        [MenuItem("Tools/Inventory/Bake Thumbnails For Selected Items", true)]
        private static bool BakeSelectedValidate() =>
            Selection.GetFiltered<Item>(SelectionMode.Assets).Length > 0;

        private static void Process()
        {
            if (_pending == null || _pending.Count == 0)
            {
                Finish();
                return;
            }

            var item = _pending.Peek();
            var model = item.PreviewModel;

            if (model == null)
            {
                Debug.LogWarning($"'{item.name}' has no PreviewModel; skipped.", item);
                Advance();
                return;
            }

            var preview = AssetPreview.GetAssetPreview(model);
            if (preview == null || AssetPreview.IsLoadingAssetPreviews())
            {
                WaitOrSkip(item);
                return;
            }

            Save(item, preview);
            Advance();
        }

        private static void WaitOrSkip(Item item)
        {
            if (++_waited <= MaxWaitFrames) return;
            Debug.LogWarning($"Timed out waiting for a preview of '{item.name}'; skipped.", item);
            Advance();
        }

        private static void Advance()
        {
            _pending.Dequeue();
            _waited = 0;
        }

        private static void Save(Item item, Texture2D preview)
        {
            string path = $"{OutputFolder}/{item.name}.png";

            var readable = ToReadable(preview);
            File.WriteAllBytes(path, readable.EncodeToPNG());
            Object.DestroyImmediate(readable);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            ConfigureAsSprite(path);

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                Debug.LogWarning($"Baked a PNG for '{item.name}' but could not load a Sprite at '{path}'; its Icon was left unchanged.", item);
                return;
            }

            var serialized = new SerializedObject(item);
            serialized.FindProperty("_icon").objectReferenceValue = sprite;
            serialized.ApplyModifiedProperties();

            Debug.Log($"Baked thumbnail for '{item.name}'.", item);
        }

        private static Texture2D ToReadable(Texture2D source)
        {
            var temporary = RenderTexture.GetTemporary(source.width, source.height);
            Graphics.Blit(source, temporary);

            var previous = RenderTexture.active;
            RenderTexture.active = temporary;

            var readable = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
            readable.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            readable.Apply();

            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(temporary);
            return readable;
        }

        private static void ConfigureAsSprite(string path)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer) return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        private static void Finish()
        {
            EditorApplication.update -= Process;
            _pending = null;

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Item thumbnail baking complete.");
        }
    }
}
