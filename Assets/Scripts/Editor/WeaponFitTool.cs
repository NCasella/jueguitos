using System.Linq;
using Combat.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JueguitosEditor
{
    /// <summary>
    /// Flujo de dos pasos para el agarre: ubicas el arma a ojo una vez, la horneas como Grip,
    /// y de ahi en mas el arma se encastra sola contra cualquier mano.
    /// </summary>
    public static class WeaponFitTool
    {
        private const string SocketName = "WeaponSocket";
        private const string GripName = "Grip";

        [MenuItem("Tools/Jueguitos/Agarres/Encastrar armas en la mano %#g", false, 10)]
        private static void SnapAll()
        {
            if (!TryGetContext(out var player, out var socket)) return;

            var guns = player.GetComponentsInChildren<Gun>(true);
            foreach (var gun in guns)
            {
                Undo.RecordObject(gun.transform, "Encastrar arma");
                gun.SnapToSocket(socket);

                if (gun.Grip == null)
                    Debug.LogWarning($"[Grip] '{gun.name}' no tiene Grip: lo deje en el origen de la mano. " +
                                     "Ubicalo a ojo y usa 'Hornear agarre actual'.");
            }

            EditorSceneManager.MarkSceneDirty(player.scene);
            Debug.Log($"[Grip] Encastradas {guns.Length} armas.");
        }

        [MenuItem("Tools/Jueguitos/Agarres/Hornear agarre actual", false, 11)]
        private static void BakeCurrent()
        {
            if (!TryGetContext(out var player, out var socket)) return;

            var gun = Selection.activeGameObject == null ? null : Selection.activeGameObject.GetComponent<Gun>();
            if (gun == null)
            {
                Debug.LogError("[Grip] Selecciona en la Hierarchy el objeto que tiene el componente Gun " +
                               "(el arma ya ubicada a ojo en la mano) y volve a correr esto.");
                return;
            }

            var grip = gun.transform.Find(GripName);
            if (grip == null)
            {
                var go = new GameObject(GripName);
                Undo.RegisterCreatedObjectUndo(go, "Hornear agarre");
                Undo.SetTransformParent(go.transform, gun.transform, "Hornear agarre");
                grip = go.transform;
            }

            // El grip es, por definicion, donde esta el socket visto desde el arma.
            Undo.RecordObject(grip, "Hornear agarre");
            grip.SetPositionAndRotation(socket.position, socket.rotation);
            grip.localScale = Vector3.one;

            AssignGrip(gun, grip);

            EditorSceneManager.MarkSceneDirty(player.scene);
            Debug.Log($"[Grip] Agarre de '{gun.name}' horneado en '{GripName}'. " +
                      "Ya podes mover el arma: 'Encastrar armas en la mano' la devuelve a su lugar.");
        }

        /// <summary>El campo es privado, asi que se asigna por SerializedObject en vez de por codigo.</summary>
        private static void AssignGrip(Gun gun, Transform grip)
        {
            var so = new SerializedObject(gun);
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
