using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JueguitosEditor
{
    /// <summary>Arma de cero la escena jugable: el edificio, una luz de sol y el Player adentro.</summary>
    public static class AsylumSceneBuilder
    {
        private const string AsylumGuid = "beef3bcde1610f04aa96275436147bb9";
        private const string PlayerGuid = "e2111e7ae2c024e65a1b1b379a1a9e99";
        private const string ScenePath = "Assets/Scenes/Asylum.unity";

        [MenuItem("Tools/Jueguitos/Crear escena del Asylum", false, 30)]
        private static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var asylumPrefab = Load(AsylumGuid, "Asylum.prefab");
            var playerPrefab = Load(PlayerGuid, "Player.prefab");
            if (asylumPrefab == null || playerPrefab == null) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var asylum = (GameObject)PrefabUtility.InstantiatePrefab(asylumPrefab, scene);
            asylum.transform.position = Vector3.zero;

            AddSun();

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab, scene);
            player.transform.position = FindSpawn(asylum);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();

            Debug.Log($"[Escena] '{ScenePath}' creada. Player en {player.transform.position}. " +
                      "Si quedo dentro de una pared, movelo y corre 'Apoyar Player en el piso'.");
        }

        /// <summary>Show.unity no trae ninguna: el asset se apoya solo en sus 96 luces internas.</summary>
        private static void AddSun()
        {
            var go = new GameObject("Directional Light");
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
        }

        /// <summary>
        /// Busca piso tirando un rayo hacia abajo desde el centro del edificio. Arranca desde el
        /// medio de la altura y no desde arriba, para no aterrizar en el techo.
        /// </summary>
        private static Vector3 FindSpawn(GameObject asylum)
        {
            var renderers = asylum.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return Vector3.zero;

            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);

            Physics.SyncTransforms();

            return Physics.Raycast(bounds.center, Vector3.down, out var hit, bounds.size.y)
                ? hit.point
                : new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        }

        private static GameObject Load(string guid, string label)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var prefab = string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<GameObject>(path);

            if (prefab == null) Debug.LogError($"[Escena] No encontre '{label}' (guid {guid}).");
            return prefab;
        }
    }
}
