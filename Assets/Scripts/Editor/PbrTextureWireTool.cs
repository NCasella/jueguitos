using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace JueguitosEditor
{
    public static class PbrTextureWireTool
    {
        private enum TextureRole
        {
            Unknown,
            Albedo,
            Normal,
            Metallic,
            Roughness,
            MetallicSmoothness,
            Occlusion
        }

        private const string PackedSuffix = "_MetallicSmoothness";

        private static readonly (string Token, TextureRole Role)[] RoleTokens =
        {
            ("metallicsmoothness", TextureRole.MetallicSmoothness),
            ("ambientocclusion", TextureRole.Occlusion),
            ("occlusion", TextureRole.Occlusion),
            ("basecolor", TextureRole.Albedo),
            ("albedo", TextureRole.Albedo),
            ("diffuse", TextureRole.Albedo),
            ("colour", TextureRole.Albedo),
            ("color", TextureRole.Albedo),
            ("normal", TextureRole.Normal),
            ("metalness", TextureRole.Metallic),
            ("metallic", TextureRole.Metallic),
            ("roughness", TextureRole.Roughness),
            ("ao", TextureRole.Occlusion)
        };

        [MenuItem("Tools/Jueguitos/Materiales/Cablear texturas PBR", false, 50)]
        private static void WireSelection()
        {
            var materials = Selection.GetFiltered<Material>(SelectionMode.Assets);
            var textures = Selection.GetFiltered<Texture2D>(SelectionMode.Assets);

            if (materials.Length == 0 || textures.Length == 0)
            {
                Debug.LogError("[PBR] Selecciona en el Project los materiales y las texturas juntos " +
                               "(un material y su juego de mapas) y volve a correr esto.");
                return;
            }

            var pathByRole = ClassifyByRole(textures);
            if (pathByRole.Count == 0)
            {
                Debug.LogError("[PBR] Ninguna textura seleccionada tiene un sufijo reconocible " +
                               "(BaseColor, Normal, Metallic, Roughness, AO).");
                return;
            }

            foreach (var pair in pathByRole)
                ApplyImportSettings(pair.Value, pair.Key);

            if (!pathByRole.ContainsKey(TextureRole.MetallicSmoothness) &&
                pathByRole.TryGetValue(TextureRole.Metallic, out var metallicPath) &&
                pathByRole.TryGetValue(TextureRole.Roughness, out var roughnessPath))
            {
                var packedPath = PackMetallicSmoothness(metallicPath, roughnessPath);
                if (!string.IsNullOrEmpty(packedPath)) pathByRole[TextureRole.MetallicSmoothness] = packedPath;
            }

            foreach (var material in materials)
                Wire(material, pathByRole);

            AssetDatabase.SaveAssets();
            Debug.Log($"[PBR] Cableados {materials.Length} materiales con los mapas: " +
                      string.Join(", ", pathByRole.Keys) + ".");
        }

        private static Dictionary<TextureRole, string> ClassifyByRole(IEnumerable<Texture2D> textures)
        {
            var pathByRole = new Dictionary<TextureRole, string>();

            foreach (var texture in textures)
            {
                var path = AssetDatabase.GetAssetPath(texture);
                var role = RoleOf(Path.GetFileNameWithoutExtension(path));

                if (role == TextureRole.Unknown)
                {
                    Debug.LogWarning($"[PBR] No reconozco el sufijo de {texture.name}: la salteo.");
                    continue;
                }

                if (pathByRole.TryGetValue(role, out var taken))
                {
                    Debug.LogWarning($"[PBR] {texture.name} y {Path.GetFileNameWithoutExtension(taken)} " +
                                     $"son ambas {role}: me quedo con la primera.");
                    continue;
                }

                pathByRole[role] = path;
            }

            return pathByRole;
        }

        private static TextureRole RoleOf(string fileName)
        {
            var flat = fileName
                .Replace("_", string.Empty)
                .Replace(" ", string.Empty)
                .Replace("-", string.Empty)
                .ToLowerInvariant();

            foreach (var (token, role) in RoleTokens)
                if (flat.EndsWith(token)) return role;

            return TextureRole.Unknown;
        }

        private static void ApplyImportSettings(string path, TextureRole role)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer) return;

            var wantedType = role == TextureRole.Normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            var wantedSrgb = role == TextureRole.Albedo;

            if (importer.textureType == wantedType && importer.sRGBTexture == wantedSrgb) return;

            importer.textureType = wantedType;
            importer.sRGBTexture = wantedSrgb;
            importer.SaveAndReimport();
        }

        private static string PackMetallicSmoothness(string metallicPath, string roughnessPath)
        {
            var folder = Path.GetDirectoryName(metallicPath);
            if (string.IsNullOrEmpty(folder)) return null;

            var packedPath = $"{folder}/{Path.GetFileNameWithoutExtension(metallicPath)}{PackedSuffix}.png"
                .Replace('\\', '/');

            if (AssetDatabase.LoadAssetAtPath<Texture2D>(packedPath) != null) return packedPath;

            var metallic = ReadRaw(metallicPath);
            var roughness = ReadRaw(roughnessPath);

            try
            {
                if (metallic == null || roughness == null)
                {
                    Debug.LogError("[PBR] No pude leer los PNG de metallic/roughness para empaquetarlos.");
                    return null;
                }

                var packed = Pack(metallic, roughness);
                try
                {
                    File.WriteAllBytes(packedPath, packed.EncodeToPNG());
                }
                finally
                {
                    Object.DestroyImmediate(packed);
                }
            }
            finally
            {
                if (metallic != null) Object.DestroyImmediate(metallic);
                if (roughness != null) Object.DestroyImmediate(roughness);
            }

            AssetDatabase.ImportAsset(packedPath, ImportAssetOptions.ForceSynchronousImport);
            ApplyImportSettings(packedPath, TextureRole.MetallicSmoothness);

            Debug.Log($"[PBR] Empaquetado {Path.GetFileName(packedPath)} (RGB metallic, A smoothness).");
            return packedPath;
        }

        private static Texture2D Pack(Texture2D metallic, Texture2D roughness)
        {
            var width = metallic.width;
            var height = metallic.height;
            var source = metallic.GetPixels32();
            var sameSize = roughness.width == width && roughness.height == height;
            var roughSource = sameSize ? roughness.GetPixels32() : null;
            var output = new Color32[width * height];

            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            {
                var i = y * width + x;
                var rough = sameSize
                    ? roughSource[i].r
                    : (byte)Mathf.RoundToInt(
                        roughness.GetPixelBilinear((x + 0.5f) / width, (y + 0.5f) / height).r * 255f);

                var metal = source[i].r;
                output[i] = new Color32(metal, metal, metal, (byte)(255 - rough));
            }

            var packed = new Texture2D(width, height, TextureFormat.RGBA32, false, true);
            packed.SetPixels32(output);
            packed.Apply();
            return packed;
        }

        private static Texture2D ReadRaw(string path)
        {
            if (!File.Exists(path)) return null;

            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
            if (texture.LoadImage(File.ReadAllBytes(path), false)) return texture;

            Object.DestroyImmediate(texture);
            return null;
        }

        private static void Wire(Material material, Dictionary<TextureRole, string> pathByRole)
        {
            Undo.RecordObject(material, "Cablear texturas PBR");

            if (TryLoad(pathByRole, TextureRole.Albedo, out var albedo))
            {
                SetTexture(material, "_BaseMap", albedo);
                SetTexture(material, "_MainTex", albedo);
                SetColorWhite(material, "_BaseColor");
                SetColorWhite(material, "_Color");
            }

            if (TryLoad(pathByRole, TextureRole.Normal, out var normal) && SetTexture(material, "_BumpMap", normal))
                material.EnableKeyword("_NORMALMAP");

            if (TryLoad(pathByRole, TextureRole.MetallicSmoothness, out var packed) &&
                SetTexture(material, "_MetallicGlossMap", packed))
            {
                material.EnableKeyword("_METALLICSPECGLOSSMAP");
                SetFloat(material, "_SmoothnessTextureChannel", 0f);
                SetFloat(material, "_GlossMapScale", 1f);
                SetFloat(material, "_Metallic", 1f);
            }

            if (TryLoad(pathByRole, TextureRole.Occlusion, out var occlusion) &&
                SetTexture(material, "_OcclusionMap", occlusion))
                material.EnableKeyword("_OCCLUSIONMAP");

            EditorUtility.SetDirty(material);
        }

        private static bool TryLoad(Dictionary<TextureRole, string> pathByRole, TextureRole role, out Texture2D texture)
        {
            texture = pathByRole.TryGetValue(role, out var path)
                ? AssetDatabase.LoadAssetAtPath<Texture2D>(path)
                : null;

            return texture != null;
        }

        private static bool SetTexture(Material material, string property, Texture2D texture)
        {
            if (!material.HasProperty(property)) return false;

            material.SetTexture(property, texture);
            return true;
        }

        private static void SetFloat(Material material, string property, float value)
        {
            if (material.HasProperty(property)) material.SetFloat(property, value);
        }

        private static void SetColorWhite(Material material, string property)
        {
            if (material.HasProperty(property)) material.SetColor(property, Color.white);
        }
    }
}
