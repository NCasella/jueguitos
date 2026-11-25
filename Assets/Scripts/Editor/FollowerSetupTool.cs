using System.Collections.Generic;
using Actors;
using Actors.AI;
using Cameras;
using Flyweight;
using Movement;
using PlayerInput;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JueguitosEditor
{
    /// <summary>
    /// Arma el seguidor dentro de 'First Person World', para que el WorldSwitcher lo prenda solo
    /// en primera persona: modelo, colision, vision en cono, ronda por la planta baja y animaciones.
    /// Es idempotente: se puede correr varias veces sin duplicar nada ni pisar lo ya ajustado.
    /// </summary>
    public static class FollowerSetupTool
    {
        private const string WorldRootName = "First Person World";
        private const string GroundFloorZonesName = "First Floor Zones";
        private const string FollowerName = "Follower";
        private const string RouteName = "Follower Route";

        private const string RunClipPath = "Assets/Animations/Zombie/Zombie Running.fbx";
        private const string RunClipName = "Zombie Run";
        private const string IdleClipPath = "Assets/Animations/Character/Rifle Idle.fbx";
        private const string WalkClipPath = "Assets/Animations/Character/Rifle Walk.fbx";

        private const string DataRoot = "Assets/ScriptableObjectsData";
        private const string StatsFolderName = "Actors";
        private const string StatsFolder = DataRoot + "/" + StatsFolderName;
        private const string StatsPath = StatsFolder + "/FollowerStat.asset";

        private const float WalkSpeed = 1.4f;
        private const float RunSpeed = 5f;
        private const float TurnSpeed = 220f;
        private const float SameStoreyTolerance = 1f;

        [MenuItem("Tools/Jueguitos/Crear seguidor de primera persona", false, 40)]
        private static void Create()
        {
            var world = FindDeep(WorldRootName);
            if (world == null)
            {
                Debug.LogError($"[Seguidor] No encontre '{WorldRootName}' en la escena abierta.");
                return;
            }

            var player = Object.FindAnyObjectByType<Player>(FindObjectsInactive.Include);
            if (player == null)
            {
                Debug.LogError("[Seguidor] No encontre el Player en la escena.");
                return;
            }

            var model = LocomotionSetup.ImportModelAsHumanoid(FollowerBody.DefaultModelPath);
            if (model == null) return;
            FollowerBody.ExtractEmbeddedTextures(FollowerBody.DefaultModelPath);

            Physics.SyncTransforms();

            var stats = LoadOrCreateStats();
            var route = GetOrCreateRoute(world, player.transform.position.y);
            var follower = GetOrCreateFollower(world, route);
            var visual = FollowerBody.GetOrCreateVisual(follower, model);

            FollowerBody.ConfigureController(follower);
            SceneEdit.GetOrAdd<Gravity>(follower);

            SceneEdit.GetOrAdd<Walk>(follower);
            SceneEdit.GetOrAdd<Run>(follower);
            SceneEdit.GetOrAdd<Turn>(follower);

            SetupVision(SceneEdit.GetOrAdd<ConeVision>(follower));
            SceneEdit.GetOrAdd<SightAwareness>(follower);
            AssignWaypoints(SceneEdit.GetOrAdd<PatrolRoute>(follower), route);

            var followerComponent = SceneEdit.GetOrAdd<Follower>(follower);
            SceneEdit.Assign(followerComponent, "_stats", stats);
            SceneEdit.Assign(followerComponent, "_prey", player.transform);

            SetupAnimations(visual, stats);
            var driver = SceneEdit.GetOrAdd<LocomotionAnimatorDriver>(follower);
            SceneEdit.Assign(driver, "_animator", visual.GetComponent<Animator>());

            EditorSceneManager.MarkSceneDirty(follower.gameObject.scene);
            Selection.activeTransform = follower;

            Debug.Log($"[Seguidor] Listo dentro de '{WorldRootName}'. Ronda de {route.childCount} waypoints, " +
                      $"persigue a '{player.name}'. Velocidades en '{StatsPath}'.");
        }

        private static Transform GetOrCreateFollower(Transform world, Transform route)
        {
            var existing = SceneEdit.FindChild(world, FollowerName);
            if (existing != null) return existing;

            var follower = Create(FollowerName, world);
            follower.position = route.childCount > 0 ? route.GetChild(0).position : world.position;
            return follower;
        }

        private static void SetupVision(ConeVision vision)
        {
            var serialized = new SerializedObject(vision);
            var obstacles = serialized.FindProperty("_obstacles");
            if (obstacles.intValue != 0) return;

            obstacles.intValue = ~0;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetupAnimations(Transform visual, ActorStats stats)
        {
            if (!LocomotionSetup.ImportClipAsHumanoid(RunClipPath, RunClipName)) return;

            var controller = LocomotionSetup.BuildBlendTree(FollowerBody.ControllerPath,
                LocomotionSetup.LoadClip(IdleClipPath),
                LocomotionSetup.LoadClip(WalkClipPath),
                LocomotionSetup.LoadClip(RunClipPath),
                stats.WalkSpeed, stats.RunSpeed);

            if (controller == null) return;
            LocomotionSetup.Attach(controller, visual);
        }

        private static Transform GetOrCreateRoute(Transform world, float storeyHeight)
        {
            var route = SceneEdit.FindChild(world, RouteName) ?? Create(RouteName, world);
            if (route.childCount > 0) return route;

            var index = 1;
            foreach (var point in GroundFloorPatrolPoints(storeyHeight))
            {
                Create($"Waypoint {index}", route).position = point;
                index++;
            }

            if (route.childCount == 0)
                Debug.LogWarning("[Seguidor] La ronda quedo vacia: agregale waypoints a mano como hijos de " +
                                 $"'{RouteName}' y volve a correr el tool.");

            return route;
        }

        /// <summary>
        /// Siembra la ronda con el centro de las zonas de camara que estan a la misma altura que el
        /// Player, asi el seguidor no arranca patrullando el subsuelo. Las plantas estan a 1.8 m una
        /// de otra, de ahi la tolerancia. La altura del waypoint es cosmetica: el steering aplana Y.
        /// </summary>
        private static IEnumerable<Vector3> GroundFloorPatrolPoints(float storeyHeight)
        {
            var zones = FindDeep(GroundFloorZonesName);
            if (zones == null)
            {
                Debug.LogWarning($"[Seguidor] No encontre '{GroundFloorZonesName}' para sembrar la ronda.");
                yield break;
            }

            foreach (Transform zone in zones)
            {
                if (zone.GetComponent<CameraZone>() == null) continue;

                var collider = zone.GetComponent<Collider>();
                if (collider == null) continue;

                var center = collider.bounds.center;
                if (Mathf.Abs(center.y - storeyHeight) > SameStoreyTolerance) continue;

                yield return center;
            }
        }

        private static EnemyStats LoadOrCreateStats()
        {
            var existing = AssetDatabase.LoadAssetAtPath<EnemyStats>(StatsPath);
            if (existing != null) return existing;

            if (!AssetDatabase.IsValidFolder(StatsFolder))
                AssetDatabase.CreateFolder(DataRoot, StatsFolderName);

            var stats = ScriptableObject.CreateInstance<EnemyStats>();
            AssetDatabase.CreateAsset(stats, StatsPath);

            var serialized = new SerializedObject(stats);
            serialized.FindProperty("_actorStruct.WalkSpeed").floatValue = WalkSpeed;
            serialized.FindProperty("_actorStruct.RunSpeed").floatValue = RunSpeed;
            serialized.FindProperty("_actorStruct.TurnSpeed").floatValue = TurnSpeed;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.SaveAssets();
            return stats;
        }

        private static void AssignWaypoints(PatrolRoute patrol, Transform route)
        {
            var serialized = new SerializedObject(patrol);
            var waypoints = serialized.FindProperty("_waypoints");

            waypoints.arraySize = route.childCount;
            for (var i = 0; i < route.childCount; i++)
                waypoints.GetArrayElementAtIndex(i).objectReferenceValue = route.GetChild(i);

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Transform Create(string name, Transform parent)
        {
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, "Crear seguidor");
            Undo.SetTransformParent(go.transform, parent, "Crear seguidor");
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            return go.transform;
        }

        private static Transform FindDeep(string name)
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                var match = FindDeep(root.transform, name);
                if (match != null) return match;
            }

            return null;
        }

        private static Transform FindDeep(Transform parent, string name)
        {
            if (parent.name == name) return parent;

            foreach (Transform child in parent)
            {
                var match = FindDeep(child, name);
                if (match != null) return match;
            }

            return null;
        }
    }
}
