using System.Collections.Generic;
using System.Linq;
using Combat.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JueguitosEditor
{
    /// <summary>
    /// Monta el modelo del personaje dentro del Player y cuelga las armas de la mano derecha.
    /// Es idempotente: se puede correr varias veces sin duplicar nada.
    /// </summary>
    public static class PlayerSetupTool
    {
        private const string CharacterGuid = "60482a7a49ad94cf9b0f06bfdaeb0592"; // Business_Man.fbx
        private const string PlayerName = "Player";
        private const string VisualName = "Visual";
        private const string SocketName = "WeaponSocket";

        [MenuItem("Tools/Jueguitos/Montar personaje y armas")]
        private static void Setup()
        {
            var player = GameObject.Find(PlayerName);
            if (player == null)
            {
                Debug.LogError($"[Setup] No encontre un GameObject '{PlayerName}' en la escena abierta.");
                return;
            }

            var model = PrepareModel();
            if (model == null) return;

            var visual = GetOrCreateVisual(player.transform, model);
            var hand = FindRightHand(visual);
            if (hand == null)
            {
                Debug.LogError("[Setup] No encontre el hueso de la mano derecha. Revisa que el Rig este en Humanoid " +
                               "y que 'Optimize Game Objects' este destildado.");
                return;
            }

            var socket = GetOrCreateSocket(hand);

            var guns = CollectGuns(player.transform, visual);
            foreach (var gun in guns)
            {
                var wrapper = gun.parent;
                AttachToSocket(gun, socket);
                CleanupEmptyWrapper(wrapper, player.transform, socket);
            }

            HideCapsule(player);

            EditorSceneManager.MarkSceneDirty(player.scene);
            Selection.activeTransform = socket;

            Debug.Log($"[Setup] Listo. Modelo: '{visual.name}' · Socket en '{hand.name}' · " +
                      $"Armas movidas: {(guns.Count == 0 ? "ninguna (ya estaban)" : string.Join(", ", guns.Select(g => g.name)))}. " +
                      "Ajusta a mano la posicion/rotacion de cada arma dentro del socket.");
        }

        /// <summary>Deja el FBX importado como Humanoid y con los huesos visibles en la jerarquia.</summary>
        private static GameObject PrepareModel()
        {
            var path = AssetDatabase.GUIDToAssetPath(CharacterGuid);
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogError("[Setup] No encontre Business_Man.fbx. Si lo moviste, actualiza CharacterGuid.");
                return null;
            }

            if (AssetImporter.GetAtPath(path) is ModelImporter importer &&
                (importer.animationType != ModelImporterAnimationType.Human || importer.optimizeGameObjects))
            {
                importer.animationType = ModelImporterAnimationType.Human;
                importer.optimizeGameObjects = false;
                importer.SaveAndReimport();
                Debug.Log($"[Setup] Reimportado '{path}' como Humanoid.");
            }

            FixNormalMap(path);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        /// <summary>El normal map vino marcado como textura comun; sin esto la iluminacion sale mal.</summary>
        private static void FixNormalMap(string modelPath)
        {
            var folder = System.IO.Path.GetDirectoryName(modelPath);
            if (folder == null) return;
            var root = System.IO.Path.GetDirectoryName(folder);
            if (root == null) return;

            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { root }))
            {
                var texPath = AssetDatabase.GUIDToAssetPath(guid);
                if (!texPath.ToLowerInvariant().Contains("normal")) continue;
                if (AssetImporter.GetAtPath(texPath) is not TextureImporter tex) continue;
                if (tex.textureType == TextureImporterType.NormalMap) continue;

                tex.textureType = TextureImporterType.NormalMap;
                tex.SaveAndReimport();
                Debug.Log($"[Setup] '{texPath}' marcado como Normal Map.");
            }
        }

        private static Transform GetOrCreateVisual(Transform player, GameObject model)
        {
            var existing = player.Find(VisualName);
            if (existing != null) return existing;

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            instance.name = VisualName;
            Undo.RegisterCreatedObjectUndo(instance, "Montar personaje");
            Undo.SetTransformParent(instance.transform, player, "Montar personaje");

            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;
            return instance.transform;
        }

        /// <summary>
        /// Via Animator es lo robusto: funciona con cualquier modelo humanoide, no solo con este.
        /// El match por nombre queda de fallback para rigs Generic.
        /// </summary>
        private static Transform FindRightHand(Transform visual)
        {
            var animator = visual.GetComponent<Animator>();
            if (animator != null && animator.isHuman)
            {
                var bone = animator.GetBoneTransform(HumanBodyBones.RightHand);
                if (bone != null) return bone;
            }

            return visual.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(t =>
                {
                    var n = t.name.ToLowerInvariant();
                    return n.Contains("hand") && (n.EndsWith("_r") || n.Contains("right"));
                });
        }

        private static Transform GetOrCreateSocket(Transform hand)
        {
            var existing = hand.Find(SocketName);
            if (existing != null) return existing;

            var go = new GameObject(SocketName);
            Undo.RegisterCreatedObjectUndo(go, "Crear socket");
            Undo.SetTransformParent(go.transform, hand, "Crear socket");

            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            return go.transform;
        }

        /// <summary>
        /// Devuelve el transform que lleva el Gun, no el hijo directo del Player. La Pistol vive dentro
        /// de un wrapper vacio con un offset que cancela el del wrapper: si movemos el wrapper y dejamos
        /// el hijo, ese offset queda suelto y el arma se va al otro lado del mapa.
        /// </summary>
        private static List<Transform> CollectGuns(Transform player, Transform visual)
        {
            return player.Cast<Transform>()
                .Where(child => child != visual)
                .SelectMany(child => child.GetComponentsInChildren<Gun>(true))
                .Select(gun => gun.transform)
                .ToList();
        }

        /// <summary>Borra el wrapper que queda huerfano despues de sacarle el arma.</summary>
        private static void CleanupEmptyWrapper(Transform wrapper, Transform player, Transform socket)
        {
            if (wrapper == null || wrapper == player || wrapper == socket) return;
            if (wrapper.childCount > 0) return;
            if (wrapper.GetComponents<Component>().Length > 1) return; // tiene algo mas que el Transform

            Debug.Log($"[Setup] Borrado el wrapper vacio '{wrapper.name}'.");
            Undo.DestroyObjectImmediate(wrapper.gameObject);
        }

        private static void AttachToSocket(Transform gun, Transform socket)
        {
            var worldScale = gun.lossyScale;

            Undo.SetTransformParent(gun, socket, "Montar arma");
            Undo.RecordObject(gun, "Montar arma");

            gun.localPosition = Vector3.zero;
            gun.localRotation = Quaternion.identity;

            // El socket hereda la escala del Player (0.3) y del hueso, asi que hay que compensar
            // o el arma cambia de tamano al cambiar de padre.
            var parentScale = socket.lossyScale;
            gun.localScale = new Vector3(
                Mathf.Approximately(parentScale.x, 0f) ? worldScale.x : worldScale.x / parentScale.x,
                Mathf.Approximately(parentScale.y, 0f) ? worldScale.y : worldScale.y / parentScale.y,
                Mathf.Approximately(parentScale.z, 0f) ? worldScale.z : worldScale.z / parentScale.z);
        }

        private static void HideCapsule(GameObject player)
        {
            var renderer = player.GetComponent<MeshRenderer>();
            if (renderer == null || !renderer.enabled) return;

            Undo.RecordObject(renderer, "Ocultar capsula");
            renderer.enabled = false;
        }
    }
}
