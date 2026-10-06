using UnityEditor;
using UnityEngine;

namespace JueguitosEditor
{
    internal static class SceneEdit
    {
        internal static T GetOrAdd<T>(Transform target) where T : Component
        {
            var existing = target.GetComponent<T>();
            return existing != null ? existing : Undo.AddComponent<T>(target.gameObject);
        }

        internal static void Assign(Component component, string property, Object value)
        {
            var serialized = new SerializedObject(component);
            serialized.FindProperty(property).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static Transform FindChild(Transform parent, string name)
        {
            foreach (Transform child in parent)
                if (child.name == name) return child;

            return null;
        }
    }
}
