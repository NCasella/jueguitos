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
        private const string VisualName = "Visual";

        private const string ModelPath = "Assets/ASSets importados/Characters/zombie/source/character.fbx";
        private const string RunClipPath = "Assets/Animations/Zombie/Zombie Running.fbx";
        private const string RunClipName = "Zombie Run";
        private const string IdleClipPath = "Assets/Animations/Character/Rifle Idle.fbx";
        private const string WalkClipPath = "Assets/Animations/Character/Rifle Walk.fbx";
        private const string ControllerPath = "Assets/Animations/Zombie/FollowerLocomotion.controller";

        private const string DataRoot = "Assets/ScriptableObjectsData";
        private const string StatsFolderName = "Actors";
        private const string StatsFolder = DataRoot + "/" + StatsFolderName;
        private const string StatsPath = StatsFolder + "/FollowerStat.asset";

        private const float ControllerHeight = 1.8f;
        private const float ControllerRadius = 0.3f;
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

            var player = Object.FindAnyObjectByType<FirstPersonInputManager>(FindObjectsInactive.Include);
            if (player == null)
            {
                Debug.LogError("[Seguidor] No encontre el Player (ningun FirstPersonInputManager en la escena).");
                return;
            }

            var model = LocomotionSetup.ImportModelAsHumanoid(ModelPath);
            if (model == null) return;

            Physics.SyncTransforms();

            var stats = LoadOrCreateStats();
            var route = GetOrCreateRoute(world, player.transform.position.y);
            var follower = GetOrCreateFollower(world, route);
            var visual = GetOrCreateVisual(follower, model);

            ConfigureController(follower);
            GetOrAdd<Gravity>(follower);

            GetOrAdd<Walk>(follower);
            GetOrAdd<Run>(follower);
            GetOrAdd<Turn>(follower);

            SetupVision(GetOrAdd<ConeVision>(follower));
            AssignWaypoints(GetOrAdd<PatrolRoute>(follower), route);

            var followerComponent = GetOrAdd<Follower>(follower);
            Assign(followerComponent, "_stats", stats);
            Assign(followerComponent, "_prey", player.transform);

            SetupAnimations(visual, stats);
            Assign(GetOrAdd<LocomotionAnimatorDriver>(follower), "_animator", visual.GetComponent<Animator>());

            EditorSceneManager.MarkSceneDirty(follower.gameObject.scene);
            Selection.activeTransform = follower;

            Debug.Log($"[Seguidor] Listo dentro de '{WorldRootName}'. Ronda de {route.childCount} waypoints, " +
                      $"persigue a '{player.name}'. Velocidades en '{StatsPath}'.");
        }

        private static Transform GetOrCreateFollower(Transform world, Transform route)
        {
            var existing = FindChild(world, FollowerName);
            if (existing != null) return existing;

            var follower = Create(FollowerName, world);
            follower.position = route.childCount > 0 ? route.GetChild(0).position : world.position;
            return follower;
        }

        private static Transform GetOrCreateVisual(Transform follower, GameObject model)
        {
            var existing = FindChild(follower, VisualName);
            if (existing != null && existing.GetComponentInChildren<SkinnedMeshRenderer>() != null) return existing;
            if (existing != null) Undo.DestroyObjectImmediate(existing.gameObject);

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            instance.name = VisualName;
            Undo.RegisterCreatedObjectUndo(instance, "Crear seguidor");
            Undo.SetTransformParent(instance.transform, follower, "Crear seguidor");

            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;
            return instance.transform;
        }

        private static void ConfigureController(Transform follower)
        {
            var controller = GetOrAdd<CharacterController>(follower);
            Undo.RecordObject(controller, "Crear seguidor");
            controller.height = ControllerHeight;
            controller.radius = ControllerRadius;
            controller.center = Vector3.up * (ControllerHeight * 0.5f);
            controller.slopeLimit = 45f;
            controller.stepOffset = 0.3f;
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

            var controller = LocomotionSetup.BuildBlendTree(ControllerPath,
                LocomotionSetup.LoadClip(IdleClipPath),
                LocomotionSetup.LoadClip(WalkClipPath),
                LocomotionSetup.LoadClip(RunClipPath),
                stats.WalkSpeed, stats.RunSpeed);

            if (controller == null) return;
            LocomotionSetup.Attach(controller, visual);
        }

        private static Transform GetOrCreateRoute(Transform world, float storeyHeight)
        {
            var route = FindChild(world, RouteName) ?? Create(RouteName, world);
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

        private static T GetOrAdd<T>(Transform target) where T : Component
        {
            var existing = target.GetComponent<T>();
            return existing != null ? existing : Undo.AddComponent<T>(target.gameObject);
        }

        private static void Assign(Component component, string property, Object value)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty(property).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Transform FindChild(Transform parent, string name)
        {
            foreach (Transform child in parent)
                if (child.name == name) return child;

            return null;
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
