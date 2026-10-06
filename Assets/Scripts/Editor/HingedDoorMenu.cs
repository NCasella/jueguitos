using System;
using Doors;
using UnityEditor;
using UnityEngine;

namespace JueguitosEditor
{
    public static class HingedDoorMenu
    {
        private const string HingeProperty = "_hinge";

        [MenuItem("CONTEXT/HingedDoor/Bisagra en el borde X-")]
        private static void SnapToNegativeEdge(MenuCommand command) => Snap(command, bounds => bounds.min.x);

        [MenuItem("CONTEXT/HingedDoor/Bisagra en el borde X+")]
        private static void SnapToPositiveEdge(MenuCommand command) => Snap(command, bounds => bounds.max.x);

        private static void Snap(MenuCommand command, Func<Bounds, float> edge)
        {
            var door = (HingedDoor)command.context;
            var filter = door.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null)
            {
                Debug.LogError($"[Puerta] '{door.name}' no tiene una malla para ubicar la bisagra.", door);
                return;
            }

            var bounds = filter.sharedMesh.bounds;
            var serialized = new SerializedObject(door);
            serialized.FindProperty(HingeProperty).vector3Value =
                new Vector3(edge(bounds), bounds.center.y, bounds.center.z);
            serialized.ApplyModifiedProperties();
        }
    }
}
