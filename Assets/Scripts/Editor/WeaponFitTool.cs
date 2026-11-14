using System.Linq;
using Inventory;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JueguitosEditor
{
    /// <summary>
    /// Flujo de dos pasos para el agarre: ubicas el objeto a ojo una vez, lo horneas como Grip,
    /// y de ahi en mas se encastra solo contra cualquier mano.
    /// </summary>
    public static class WeaponFitTool
    {
        private const string SocketName = "WeaponSocket";
        private const string GripName = "Grip";

        [MenuItem("Tools/Jueguitos/Agarres/Encastrar armas en la mano %#g", false, 10)]
        private static void SnapAll()
        {
            if (!TryGetContext(out var player, out var socket)) return;

            var helds = player.GetComponentsInChildren<HeldObject>(true);
            foreach (var held in helds)
            {
                Undo.RecordObject(held.transform, "Encastrar en la mano");
                held.SnapToSocket(socket);

                if (held.Grip == null)
                    Debug.LogWarning($"[Grip] '{held.name}' no tiene Grip: lo deje en el origen de la mano. " +
                                     "Ubicalo a ojo y usa 'Hornear agarre actual'.");
            }

            EditorSceneManager.MarkSceneDirty(player.scene);
            Debug.Log($"[Grip] Encastrados {helds.Length} objetos.");
        }

        [MenuItem("Tools/Jueguitos/Agarres/Hornear agarre actual", false, 11)]
        private static void BakeCurrent()
        {
            var held = Selection.activeGameObject == null ? null : Selection.activeGameObject.GetComponent<HeldObject>();
            var socket = held == null ? null : held.transform.parent;
            if (socket == null)
            {
                Debug.LogError("[Grip] Selecciona en la Hierarchy el objeto con un HeldObject (arma o arrojable), " +
                               "ya ubicado a ojo como hijo del socket de la mano, y volve a correr esto.");
                return;
            }

            var grip = held.transform.Find(GripName);
            if (grip == null)
            {
                var go = new GameObject(GripName);
                Undo.RegisterCreatedObjectUndo(go, "Hornear agarre");
                Undo.SetTransformParent(go.transform, held.transform, "Hornear agarre");
                grip = go.transform;
            }

            Undo.RecordObject(grip, "Hornear agarre");
            grip.SetPositionAndRotation(socket.position, socket.rotation);
            grip.localScale = Vector3.one;

            AssignGrip(held, grip);

            EditorSceneManager.MarkSceneDirty(held.gameObject.scene);
            Debug.Log($"[Grip] Agarre de '{held.name}' horneado en '{GripName}' contra '{socket.name}'.");
        }

        private static void AssignGrip(HeldObject held, Transform grip)
        {
            var so = new SerializedObject(held);
            so.FindProperty("_grip").objectReferenceValue = grip;
            so.ApplyModifiedProperties();
        }

        private static bool TryGetContext(out GameObject player, out Transform socket)
        {
            socket = null;
            player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogError("[Grip] No encontre un GameObject 'Player' en la escena abierta.");
                return false;
            }

            socket = player.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == SocketName);
            if (socket == null)
            {
                Debug.LogError($"[Grip] No encontre el '{SocketName}'. Corre primero 'Montar personaje y armas'.");
                return false;
            }

            return true;
        }
    }
}
