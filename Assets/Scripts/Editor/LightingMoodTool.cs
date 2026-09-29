using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JueguitosEditor
{
    /// <summary>
    /// Baja o restaura el brillo de la escena abierta: las luces, la luz de ambiente y los reflejos.
    /// Siempre parte de los valores autorados y no de los actuales, asi se puede correr muchas veces
    /// sin apilar recortes y el 100% vuelve al original.
    /// </summary>
    public static class LightingMoodTool
    {
        private const float LooseLightBaseIntensity = 1f;
        private const float AmbientBaseIntensity = 1f;
        private const float ReflectionBaseIntensity = 1f;

        [MenuItem("Tools/Jueguitos/Ambiente/Brillo al 100% (original)", false, 50)]
        private static void Full() => Apply(1f);

        [MenuItem("Tools/Jueguitos/Ambiente/Brillo al 60%", false, 51)]
        private static void Dim() => Apply(0.6f);

        [MenuItem("Tools/Jueguitos/Ambiente/Brillo al 40%", false, 52)]
        private static void Dark() => Apply(0.4f);

        [MenuItem("Tools/Jueguitos/Ambiente/Brillo al 25%", false, 53)]
        private static void Gloom() => Apply(0.25f);

        [MenuItem("Tools/Jueguitos/Ambiente/Brillo al 10%", false, 54)]
        private static void PitchBlack() => Apply(0.1f);

        private static void Apply(float factor)
        {
            var lights = Object.FindObjectsByType<Light>(FindObjectsInactive.Include);
            if (lights.Length == 0)
            {
                Debug.LogWarning("[Ambiente] No hay luces en la escena abierta.");
                return;
            }

            Undo.RecordObjects(lights, "Bajar brillo");

            foreach (var light in lights)
                light.intensity = BaseIntensityOf(light) * factor;

            DimEnvironment(factor);

            EditorSceneManager.MarkSceneDirty(lights[0].gameObject.scene);

            Debug.Log($"[Ambiente] Brillo al {factor:P0}. {lights.Length} luces entre " +
                      $"{lights.Min(light => light.intensity):0.##} y " +
                      $"{lights.Max(light => light.intensity):0.##}, ambiente en " +
                      $"{RenderSettings.ambientIntensity:0.##} y reflejos en " +
                      $"{RenderSettings.reflectionIntensity:0.##}.");
        }

        /// <summary>
        /// Las lamparas no son lo unico que ilumina: el ambiente del skybox es un relleno plano que
        /// bana todo el mapa por igual y los reflejos del skybox suman otro tanto. Sin bajar los dos,
        /// apagar las luces deja el mapa gris en vez de oscuro.
        /// </summary>
        private static void DimEnvironment(float factor)
        {
            if (RenderSettings.ambientMode == UnityEngine.Rendering.AmbientMode.Skybox)
                RenderSettings.ambientIntensity = AmbientBaseIntensity * factor;
            else
                Debug.LogWarning($"[Ambiente] El Ambient Mode es '{RenderSettings.ambientMode}' y no " +
                                 "Skybox, asi que la luz de ambiente quedo sin tocar. Bajala a mano en " +
                                 "Window > Rendering > Lighting > Environment.");

            RenderSettings.reflectionIntensity = ReflectionBaseIntensity * factor;
        }

        /// <summary>
        /// El original sale del prefab, que es donde estan autoradas las 96 luces del asylum. Una luz
        /// creada a mano en la escena no tiene de donde sacarlo: para esas vale el default de Unity,
        /// que es con el que AsylumSceneBuilder deja el sol.
        /// </summary>
        private static float BaseIntensityOf(Light light)
        {
            var source = PrefabUtility.GetCorrespondingObjectFromSource(light);
            return source != null ? source.intensity : LooseLightBaseIntensity;
        }
    }
}
