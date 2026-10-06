using Actors;
using Actors.AI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JueguitosEditor
{
    public class FollowerBodyWindow : EditorWindow
    {
        private Follower _follower;
        private GameObject _model;

        [MenuItem("Tools/Jueguitos/Cuerpo de seguidor...", false, 41)]
        private static void Open()
        {
            var window = GetWindow<FollowerBodyWindow>(true, "Cuerpo de seguidor");
            var selected = Selection.activeTransform;
            if (selected != null) window._follower = selected.GetComponent<Follower>();
            if (window._model == null)
                window._model = AssetDatabase.LoadAssetAtPath<GameObject>(FollowerBody.DefaultModelPath);
        }

        private void OnGUI()
        {
            _follower = (Follower)EditorGUILayout.ObjectField("Seguidor", _follower, typeof(Follower), true);
            _model = (GameObject)EditorGUILayout.ObjectField("Modelo", _model, typeof(GameObject), false);

            var isModel = _model != null && PrefabUtility.GetPrefabAssetType(_model) == PrefabAssetType.Model;
            if (_model != null && !isModel)
                EditorGUILayout.HelpBox("El modelo tiene que ser un .fbx del Project.", MessageType.Warning);

            using (new EditorGUI.DisabledScope(_follower == null || !isModel))
            {
                if (GUILayout.Button("Aplicar")) Apply(_follower.transform, AssetDatabase.GetAssetPath(_model));
            }
        }

        private static void Apply(Transform actor, string modelPath)
        {
            if (LocomotionSetup.ImportModelAsHumanoid(modelPath) == null) return;
            FollowerBody.ExtractEmbeddedTextures(modelPath);

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(FollowerBody.ControllerPath);
            if (controller == null)
            {
                Debug.LogError($"[Cuerpo] No encontre '{FollowerBody.ControllerPath}'. Corre primero " +
                               "'Tools/Jueguitos/Crear seguidor de primera persona'.");
                return;
            }

            RemovePlaceholder(actor);
            PlantController(actor);

            var visual = FollowerBody.GetOrCreateVisual(actor, model);
            LocomotionSetup.Attach(controller, visual);

            var driver = SceneEdit.GetOrAdd<LocomotionAnimatorDriver>(actor);
            SceneEdit.Assign(driver, "_animator", visual.GetComponent<Animator>());

            EditorSceneManager.MarkSceneDirty(actor.gameObject.scene);
            Debug.Log($"[Cuerpo] '{actor.name}' ahora usa '{model.name}' con las animaciones del seguidor.", actor);
        }

        private static void RemovePlaceholder(Transform actor)
        {
            DestroyIfPresent(actor.GetComponent<MeshRenderer>());
            DestroyIfPresent(actor.GetComponent<MeshFilter>());

            var box = actor.GetComponent<BoxCollider>();
            if (box != null && !box.isTrigger) Undo.DestroyObjectImmediate(box);
        }

        private static void DestroyIfPresent(Component component)
        {
            if (component != null) Undo.DestroyObjectImmediate(component);
        }

        private static void PlantController(Transform actor)
        {
            var feetBefore = FeetHeight(actor);
            FollowerBody.ConfigureController(actor);
            if (feetBefore == null) return;

            Undo.RecordObject(actor, "Cuerpo de seguidor");
            var position = actor.position;
            position.y += feetBefore.Value - FeetHeight(actor).Value;
            actor.position = position;
        }

        private static float? FeetHeight(Transform actor)
        {
            var controller = actor.GetComponent<CharacterController>();
            if (controller == null) return null;

            return actor.TransformPoint(controller.center).y - controller.height * 0.5f * actor.lossyScale.y;
        }
    }
}
