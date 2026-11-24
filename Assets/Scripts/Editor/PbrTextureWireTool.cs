using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Rendering.Universal.ShaderGUI;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace JueguitosEditor
{
    public static class PbrTextureWireTool
    {
        private enum TextureRole
        {
            Unknown,
            Albedo,
            AlbedoCutout,
            AlbedoTransparent,
            Opacity,
            OpacityMask,
            Normal,
            NormalDirectX,
            Metallic,
            Roughness,
            MetallicSmoothness,
            OcclusionRoughnessMetallic,
            Occlusion,
            Emission
        }

        private readonly struct Derivation
        {
            public readonly TextureRole Target;
            public readonly TextureRole RgbSource;
            public readonly TextureRole AlphaSource;
            public readonly bool RgbOptional;
            public readonly string Suffix;
            public readonly Func<Color32, Color32, Color32> Combine;

            public Derivation(TextureRole target, TextureRole rgbSource, TextureRole alphaSource, string suffix,
                              Func<Color32, Color32, Color32> combine, bool rgbOptional = false)
            {
                Target = target;
                RgbSource = rgbSource;
                AlphaSource = alphaSource;
                Suffix = suffix;
                Combine = combine;
                RgbOptional = rgbOptional;
            }
        }

        private const string UrpLitShaderName = "Universal Render Pipeline/Lit";
        private const float CutoutThreshold = 0.5f;
        private const float TransparentSurface = 1f;
        private const float AlphaBlend = 0f;

        private static readonly Regex UdimTileSuffix = new(@"\.1\d{3}$");

        private static readonly (string Token, TextureRole Role)[] RoleTokens =
        {
            ("metallicsmoothness", TextureRole.MetallicSmoothness),
            ("occlusionroughnessmetallic", TextureRole.OcclusionRoughnessMetallic),
            ("occlusionroughnessmetal", TextureRole.OcclusionRoughnessMetallic),
            ("albedocutout", TextureRole.AlbedoCutout),
            ("albedotransparent", TextureRole.AlbedoTransparent),
            ("opacitymask", TextureRole.OpacityMask),
            ("opacity", TextureRole.Opacity),
            ("normaldirectx", TextureRole.NormalDirectX),
            ("normalopengl", TextureRole.Normal),
            ("emission", TextureRole.Emission),
            ("emissive", TextureRole.Emission),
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

        private static readonly Derivation[] Derivations =
        {
            new(TextureRole.MetallicSmoothness, TextureRole.OcclusionRoughnessMetallic,
                TextureRole.OcclusionRoughnessMetallic, "_MetallicSmoothness",
                (orm, _) => new Color32(orm.b, orm.b, orm.b, (byte)(255 - orm.g))),
            new(TextureRole.MetallicSmoothness, TextureRole.Metallic, TextureRole.Roughness, "_MetallicSmoothness",
                (metal, rough) => new Color32(metal.r, metal.r, metal.r, (byte)(255 - rough.r)), rgbOptional: true),
            new(TextureRole.Occlusion, TextureRole.OcclusionRoughnessMetallic,
                TextureRole.OcclusionRoughnessMetallic, "_Occlusion",
                (orm, _) => new Color32(orm.r, orm.r, orm.r, 255)),
            new(TextureRole.Normal, TextureRole.NormalDirectX, TextureRole.NormalDirectX, "_NormalOpenGL",
                (normal, _) => new Color32(normal.r, (byte)(255 - normal.g), normal.b, 255)),
            new(TextureRole.AlbedoCutout, TextureRole.Albedo, TextureRole.OpacityMask, "_AlbedoCutout",
                (albedo, mask) => new Color32(albedo.r, albedo.g, albedo.b, mask.r)),
            new(TextureRole.AlbedoTransparent, TextureRole.Albedo, TextureRole.Opacity, "_AlbedoTransparent",
                (albedo, opacity) => new Color32(albedo.r, albedo.g, albedo.b, opacity.r))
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

            Wire(materials, textures);
        }

        internal static bool Wire(IReadOnlyCollection<Material> materials, IEnumerable<Texture2D> textures)
        {
            var pathByRole = ClassifyByRole(textures);
            if (pathByRole.Count == 0)
            {
                Debug.LogError("[PBR] Ninguna textura seleccionada tiene un sufijo reconocible " +
                               "(BaseColor, Normal, Metallic, Roughness, AO, ORM, Opacity, Emission).");
                return false;
            }

            foreach (var pair in pathByRole)
                ApplyImportSettings(pair.Value, pair.Key);

            AddDerivedTextures(pathByRole);

            foreach (var material in materials)
                Wire(material, pathByRole);

            AssetDatabase.SaveAssets();
            Debug.Log($"[PBR] Cableados {materials.Count} materiales con los mapas: " +
                      string.Join(", ", pathByRole.Keys) + ".");
            return true;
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
            var flat = UdimTileSuffix.Replace(fileName, string.Empty)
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
            var wantedSrgb = role is TextureRole.Albedo or TextureRole.AlbedoCutout or TextureRole.AlbedoTransparent
                                  or TextureRole.Emission;

            if (importer.textureType == wantedType && importer.sRGBTexture == wantedSrgb) return;

            importer.textureType = wantedType;
            importer.sRGBTexture = wantedSrgb;
            importer.SaveAndReimport();
        }

        private static void AddDerivedTextures(Dictionary<TextureRole, string> pathByRole)
        {
            foreach (var derivation in Derivations)
            {
                if (pathByRole.ContainsKey(derivation.Target)) continue;
                if (!pathByRole.TryGetValue(derivation.AlphaSource, out var alphaPath)) continue;
                if (!pathByRole.TryGetValue(derivation.RgbSource, out var rgbPath) && !derivation.RgbOptional) continue;

                var packedPath = PackedPath(rgbPath ?? alphaPath, derivation.Suffix);
                var packed = Pack(packedPath, rgbPath, alphaPath, derivation.Combine);
                if (packed == null) continue;

                ApplyImportSettings(packed, derivation.Target);
                pathByRole[derivation.Target] = packed;
            }
        }

        private static string PackedPath(string sourcePath, string suffix) =>
            $"{Path.GetDirectoryName(sourcePath)}/{Path.GetFileNameWithoutExtension(sourcePath)}{suffix}.png"
                .Replace('\\', '/');

        private static string Pack(string packedPath, string rgbPath, string alphaPath,
                                   Func<Color32, Color32, Color32> combine)
        {
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(packedPath) != null) return packedPath;

            var rgb = rgbPath != null ? ReadRaw(rgbPath) : null;
            var alpha = ReadRaw(alphaPath);

            try
            {
                if (alpha == null || (rgbPath != null && rgb == null))
                {
                    Debug.LogError($"[PBR] No pude leer los PNG para armar {Path.GetFileName(packedPath)}.");
                    return null;
                }

                var packed = Combine(rgb, alpha, combine);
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
                if (rgb != null) Object.DestroyImmediate(rgb);
                if (alpha != null) Object.DestroyImmediate(alpha);
            }

            AssetDatabase.ImportAsset(packedPath, ImportAssetOptions.ForceSynchronousImport);
            Debug.Log($"[PBR] Empaquetado {Path.GetFileName(packedPath)}.");
            return packedPath;
        }

        private static Texture2D Combine(Texture2D rgb, Texture2D alpha, Func<Color32, Color32, Color32> combine)
        {
            var width = rgb != null ? rgb.width : alpha.width;
            var height = rgb != null ? rgb.height : alpha.height;
            var rgbSource = rgb != null ? rgb.GetPixels32() : new Color32[width * height];
            var sameSize = alpha.width == width && alpha.height == height;
            var alphaSource = sameSize ? alpha.GetPixels32() : null;
            var output = new Color32[width * height];

            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            {
                var i = y * width + x;
                var second = sameSize
                    ? alphaSource[i]
                    : (Color32)alpha.GetPixelBilinear((x + 0.5f) / width, (y + 0.5f) / height);

                output[i] = combine(rgbSource[i], second);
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

            if (TryLoad(pathByRole, TextureRole.AlbedoTransparent, out var transparent))
            {
                WireAlbedo(material, transparent);
                MakeTransparent(material);
            }
            else if (TryLoad(pathByRole, TextureRole.AlbedoCutout, out var cutout))
            {
                WireAlbedo(material, cutout);
                EnableAlphaClip(material);
            }
            else if (TryLoad(pathByRole, TextureRole.Albedo, out var albedo))
            {
                WireAlbedo(material, albedo);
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

            if (TryLoad(pathByRole, TextureRole.Emission, out var emission) &&
                SetTexture(material, "_EmissionMap", emission))
                EnableEmission(material);

            RefreshUrpKeywords(material);
            EditorUtility.SetDirty(material);
        }

        private static void WireAlbedo(Material material, Texture2D albedo)
        {
            SetTexture(material, "_BaseMap", albedo);
            SetTexture(material, "_MainTex", albedo);
            SetColorWhite(material, "_BaseColor");
            SetColorWhite(material, "_Color");
        }

        private static void EnableAlphaClip(Material material)
        {
            SetFloat(material, "_AlphaClip", 1f);
            SetFloat(material, "_Cutoff", CutoutThreshold);
            SetFloat(material, "_Cull", (float)CullMode.Off);
        }

        private static void MakeTransparent(Material material)
        {
            SetFloat(material, "_Surface", TransparentSurface);
            SetFloat(material, "_Blend", AlphaBlend);
        }

        private static void EnableEmission(Material material)
        {
            SetColorWhite(material, "_EmissionColor");
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags &= ~MaterialGlobalIlluminationFlags.EmissiveIsBlack;
        }

        private static void RefreshUrpKeywords(Material material)
        {
            if (material.shader.name == UrpLitShaderName)
                BaseShaderGUI.SetMaterialKeywords(material, LitGUI.SetMaterialKeywords);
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
