using System.Linq;
using Flyweight;
using Movement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JueguitosEditor
{
    /// <summary>
    /// Lleva al Player a la unidad del Abandoned_Asylum (1 unidad = 1 metro) y le pone
    /// colision de verdad. Hasta ahora la escena mezclaba escalas puestas a ojo.
    /// </summary>
    public static class PlayerScaleTool
    {
        private const float CharacterHeight = 1.8f;
        private const float CharacterRadius = 0.3f;
        private const float WalkSpeed = 1.4f;  // m/s de una persona caminando
        private const float RunSpeed = 5f;     // m/s corriendo

        [MenuItem("Tools/Jueguitos/Pasar a escala 1 unidad = 1 metro", false, 20)]
        private static void RescaleToMeters()
        {
            var player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogError("[Escala] No encontre un GameObject 'Player' en la escena abierta.");
                return;
            }

            Undo.RegisterFullObjectHierarchyUndo(player, "Pasar a escala 1:1");

            player.transform.localScale = Vector3.one;

            var visual = player.transform.Find("Visual");
            if (visual != null) visual.localPosition = Vector3.zero;

            FixCamera(player.transform);
            FixCollision(player);
            FixStats();

            EditorSceneManager.MarkSceneDirty(player.scene);

            // Los umbrales del blend tree quedaron grabados con las velocidades viejas.
            EditorApplication.ExecuteMenuItem("Tools/Jueguitos/Configurar animaciones");

            Debug.Log($"[Escala] Player a 1:1. Personaje ~{CharacterHeight} m, " +
                      $"velocidades {WalkSpeed}/{RunSpeed} m/s. Ahora usa 'Apoyar Player en el piso'.");
        }

        private static void FixCamera(Transform player)
        {
            var camera = player.Find("Main Camera");
            if (camera == null) return;

            // Tenia localScale 3.3333 compensando el 0.3 del padre; sin ese 0.3 sobra.
            camera.localScale = Vector3.one;
            camera.localPosition = new Vector3(0.9f, 1.6f, -3f);
            camera.localEulerAngles = new Vector3(5f, 0f, 0f);
        }

        private static void FixCollision(GameObject player)
        {
            var capsule = player.GetComponent<CapsuleCollider>();
            if (capsule != null) Undo.DestroyObjectImmediate(capsule);

            var controller = player.GetComponent<CharacterController>();
            if (controller == null) controller = Undo.AddComponent<CharacterController>(player);

            Undo.RecordObject(controller, "Pasar a escala 1:1");
            controller.radius = CharacterRadius;
            controller.height = CharacterHeight;
            controller.center = new Vector3(0f, CharacterHeight / 2f, 0f);
            controller.slopeLimit = 45f;
            controller.stepOffset = 0.3f;

            if (player.GetComponent<Gravity>() == null) Undo.AddComponent<Gravity>(player);
        }

        private static void FixStats()
        {
            var guid = AssetDatabase.FindAssets("t:PlayerStats").FirstOrDefault();
            if (guid == null) return;

            var stats = AssetDatabase.LoadAssetAtPath<ActorStats>(AssetDatabase.GUIDToAssetPath(guid));
            var so = new SerializedObject(stats);
            so.FindProperty("_actorStruct.WalkSpeed").floatValue = WalkSpeed;
            so.FindProperty("_actorStruct.RunSpeed").floatValue = RunSpeed;
            so.ApplyModifiedProperties();
        }

        [MenuItem("Tools/Jueguitos/Apoyar Player en el piso", false, 21)]
        private static void DropToFloor()
        {
            var player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogError("[Escala] No encontre un GameObject 'Player' en la escena abierta.");
                return;
            }

            var origin = player.transform.position + Vector3.up * 2f;
            var hit = Physics.RaycastAll(origin, Vector3.down, 200f)
                .Where(h => !h.transform.IsChildOf(player.transform))
                .OrderBy(h => h.distance)
                .FirstOrDefault();

            if (hit.collider == null)
            {
                Debug.LogError("[Escala] No hay piso debajo del Player. Movelo a mano sobre el edificio y repeti.");
                return;
            }

            Undo.RecordObject(player.transform, "Apoyar en el piso");
            player.transform.position = hit.point;

            EditorSceneManager.MarkSceneDirty(player.scene);
            Debug.Log($"[Escala] Player apoyado sobre '{hit.collider.name}' en {hit.point}.");
        }
    }
}
