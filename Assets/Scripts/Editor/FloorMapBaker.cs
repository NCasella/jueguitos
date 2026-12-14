using System.Collections.Generic;
using System.IO;
using Actors;
using Gamemodes;
using Map;
using Unity.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JueguitosEditor
{
    public static class FloorMapBaker
    {
        private const string OutputFolder = "Assets/Textures/Map";
        private const string ImageProperty = "_image";

        private const float PixelsPerMetre = 20f;
        private const int MaxTextureSize = 4096;
        private const float CutHeight = 1.5f;
        private const float BelowFloorReach = 0.5f;
        private const float FloorThickness = 0.25f;

        private const int RowsPerBatch = 32;
        private const int MinCommandsPerJob = 256;

        private static readonly Color32 BackgroundColour = new(0, 0, 0, 0);
        private static readonly Color32 FloorColour = new(74, 74, 74, 255);
        private static readonly Color32 FurnitureColour = new(112, 112, 112, 255);
        private static readonly Color32 WallColour = new(205, 205, 205, 255);

        private static readonly Vector3[] Sideways = { Vector3.right, Vector3.left, Vector3.forward, Vector3.back };
        private static readonly int RaysPerPixel = 1 + Sideways.Length;

        private static readonly QueryParameters DownwardQuery =
            new(Physics.DefaultRaycastLayers, false, QueryTriggerInteraction.Ignore, false);

        private static readonly QueryParameters SidewaysQuery =
            new(Physics.DefaultRaycastLayers, false, QueryTriggerInteraction.Ignore, true);

        private readonly struct Grid
        {
            public readonly Rect Footprint;
            public readonly int Width;
            public readonly int Height;

            public Grid(Rect footprint)
            {
                Footprint = footprint;
                Width = PixelCount(footprint.width);
                Height = PixelCount(footprint.height);
            }

            public float PixelSize => Footprint.width / Width;
            public float LongestSide => Mathf.Max(Footprint.width, Footprint.height);

            public Vector3 PixelCentre(int x, int y, float height) => new(
                Footprint.xMin + (x + 0.5f) * Footprint.width / Width,
                height,
                Footprint.yMin + (y + 0.5f) * Footprint.height / Height);

            private static int PixelCount(float metres) =>
                Mathf.Clamp(Mathf.CeilToInt(metres * PixelsPerMetre), 1, MaxTextureSize);
        }

        [MenuItem("Tools/Jueguitos/Bake Floor Map", false, 60)]
        private static void Bake()
        {
            var map = Object.FindAnyObjectByType<FloorMap>();
            if (map == null)
            {
                Debug.LogError("[Map] No FloorMap found in the open scene.");
                return;
            }

            var floors = map.Floors;
            if (floors.Count == 0)
            {
                Debug.LogError("[Map] The FloorMap has no MapFloor children.", map);
                return;
            }

            Directory.CreateDirectory(OutputFolder);
            var grid = new Grid(map.Footprint);
            var hidden = HideNonSharedObjects();

            try
            {
                Physics.SyncTransforms();
                for (int i = 0; i < floors.Count; i++)
                    BakeFloor(grid, floors[i], i, floors.Count);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                foreach (var go in hidden) go.SetActive(true);
                Physics.SyncTransforms();
            }

            EditorSceneManager.MarkSceneDirty(map.gameObject.scene);
            Debug.Log($"[Map] Baked {floors.Count} floor(s) at {grid.Width}x{grid.Height} px into '{OutputFolder}'.", map);
        }

        private static List<GameObject> HideNonSharedObjects()
        {
            var candidates = new List<GameObject>();

            var switcher = Object.FindAnyObjectByType<WorldSwitcher>();
            if (switcher != null)
            {
                candidates.Add(switcher.ThirdPersonWorld);
                candidates.Add(switcher.FirstPersonWorld);
            }
            else Debug.LogWarning("[Map] No WorldSwitcher found; world-specific props will be baked into the map.");

            var player = Object.FindAnyObjectByType<Player>();
            if (player != null) candidates.Add(player.gameObject);

            var hidden = new List<GameObject>();
            foreach (var go in candidates)
            {
                if (go == null || !go.activeSelf) continue;
                go.SetActive(false);
                hidden.Add(go);
            }

            return hidden;
        }

        private static void BakeFloor(Grid grid, MapFloor floor, int floorIndex, int floorCount)
        {
            var pixels = new Color32[grid.Width * grid.Height];

            for (int row = 0; row < grid.Height; row += RowsPerBatch)
            {
                float progress = (floorIndex + (float)row / grid.Height) / floorCount;
                EditorUtility.DisplayProgressBar("Bake Floor Map", $"Baking '{floor.name}'", progress);

                ClassifyRows(grid, floor.Elevation, row, Mathf.Min(RowsPerBatch, grid.Height - row), pixels);
            }

            string path = $"{OutputFolder}/Map_{FileSafe(floor.name)}.png";
            WritePng(path, grid, pixels);
            ConfigureAsSprite(path);

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                Debug.LogWarning($"[Map] Wrote '{path}' but could not load it as a Sprite; '{floor.name}' was left unchanged.", floor);
                return;
            }

            SceneEdit.Assign(floor, ImageProperty, sprite);
        }

        private static void ClassifyRows(Grid grid, float elevation, int firstRow, int rowCount, Color32[] pixels)
        {
            int pixelCount = grid.Width * rowCount;
            var commands = new NativeArray<RaycastCommand>(pixelCount * RaysPerPixel, Allocator.TempJob);
            var hits = new NativeArray<RaycastHit>(pixelCount * RaysPerPixel, Allocator.TempJob);

            try
            {
                FillCommands(commands, grid, elevation, firstRow, pixelCount);
                RaycastCommand.ScheduleBatch(commands, hits, MinCommandsPerJob, 1).Complete();

                float wallReach = grid.PixelSize / 2f;
                int offset = firstRow * grid.Width;
                for (int p = 0; p < pixelCount; p++)
                    pixels[offset + p] = Classify(hits, p * RaysPerPixel, elevation, wallReach);
            }
            finally
            {
                commands.Dispose();
                hits.Dispose();
            }
        }

        private static void FillCommands(NativeArray<RaycastCommand> commands, Grid grid, float elevation, int firstRow, int pixelCount)
        {
            float cut = elevation + CutHeight;
            for (int p = 0; p < pixelCount; p++)
            {
                var origin = grid.PixelCentre(p % grid.Width, firstRow + p / grid.Width, cut);
                int first = p * RaysPerPixel;

                commands[first] = new RaycastCommand(origin, Vector3.down, DownwardQuery, CutHeight + BelowFloorReach);
                for (int d = 0; d < Sideways.Length; d++)
                    commands[first + 1 + d] = new RaycastCommand(origin, Sideways[d], SidewaysQuery, grid.LongestSide);
            }
        }

        private static Color32 Classify(NativeArray<RaycastHit> hits, int first, float elevation, float wallReach)
        {
            if (IsWall(hits, first + 1, wallReach)) return WallColour;

            var ground = hits[first];
            if (ground.collider == null) return BackgroundColour;

            return ground.point.y - elevation <= FloorThickness ? FloorColour : FurnitureColour;
        }

        private static bool IsWall(NativeArray<RaycastHit> hits, int first, float wallReach)
        {
            bool isEnclosed = true;

            for (int d = 0; d < Sideways.Length; d++)
            {
                var hit = hits[first + d];
                if (hit.collider == null)
                {
                    isEnclosed = false;
                    continue;
                }

                if (hit.distance <= wallReach) return true;
                if (!IsBackface(hit, Sideways[d])) isEnclosed = false;
            }

            return isEnclosed;
        }

        private static bool IsBackface(RaycastHit hit, Vector3 direction) => Vector3.Dot(hit.normal, direction) > 0f;

        private static void WritePng(string path, Grid grid, Color32[] pixels)
        {
            var texture = new Texture2D(grid.Width, grid.Height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.Apply();

            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }

        private static void ConfigureAsSprite(string path)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer) return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = MaxTextureSize;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static string FileSafe(string name) => string.Concat(name.Split(Path.GetInvalidFileNameChars()));
    }
}
