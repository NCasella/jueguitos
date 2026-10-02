using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace JueguitosEditor
{
    /// <summary>
    /// Pasos compartidos por los setups de animacion: reimportar FBX de Mixamo como Humanoid
    /// y armar un blend tree de locomocion manejado por un unico parametro de velocidad.
    /// </summary>
    internal static class LocomotionSetup
    {
        internal const string SpeedParam = "Speed";

        /// <summary>
        /// Cada clip genera su propio Avatar en vez de copiar el del personaje. 'Copy From Other'
        /// exige que los transforms se llamen igual, y Mixamo usa 'mixamorig:Hips' contra el 'Hips'
        /// del Business_Man. Con dos Avatares humanoides Unity retargetea solo, que es para lo que existe.
        /// </summary>
        internal static bool ImportClipAsHumanoid(string path, string clipName)
        {
            if (AssetImporter.GetAtPath(path) is not ModelImporter importer)
            {
                Debug.LogError($"[Anim] No encontre '{path}'.");
                return false;
            }

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.sourceAvatar = null;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();

            // Recien despues del reimport el importer expone los clips con el rig ya resuelto.
            var authoredClips = importer.clipAnimations;
            var clips = authoredClips.Length > 0 ? authoredClips : importer.defaultClipAnimations;
            if (clips.Length == 0)
            {
                // Asignar un array vacio a clipAnimations borraria los clips en vez de dejarlos como estan.
                Debug.LogError($"[Anim] '{path}' se importo sin clips. Revisa que sea un FBX de animacion.");
                return false;
            }

            // Sin loopTime los clips se cortan y el personaje se congela al final del primer ciclo.
            for (var i = 0; i < clips.Length; i++)
            {
                clips[i].name = clipName;
                clips[i].loopTime = true;
            }
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
            return true;
        }

        /// <summary>
        /// Deja el modelo como Humanoid con los huesos visibles. No toca los materiales y solo
        /// reimporta si hace falta: Unity nulea las texturas en cada reimport.
        /// </summary>
        internal static GameObject ImportModelAsHumanoid(string path)
        {
            if (AssetImporter.GetAtPath(path) is not ModelImporter importer)
            {
                Debug.LogError($"[Anim] No encontre el modelo '{path}'.");
                return null;
            }

            if (importer.animationType != ModelImporterAnimationType.Human || importer.optimizeGameObjects)
            {
                importer.animationType = ModelImporterAnimationType.Human;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                importer.optimizeGameObjects = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        internal static Avatar FindAvatar(string modelPath) =>
            AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<Avatar>().FirstOrDefault();

        internal static AnimationClip LoadClip(string path)
        {
            var clip = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<AnimationClip>()
                .FirstOrDefault(candidate => !candidate.name.StartsWith("__preview__"));

            if (clip == null) Debug.LogError($"[Anim] '{path}' no expuso ningun AnimationClip.");
            return clip;
        }

        internal static AnimatorController BuildBlendTree(string controllerPath, AnimationClip idle,
                                                          AnimationClip walk, AnimationClip run,
                                                          float walkSpeed, float runSpeed)
        {
            if (idle == null || walk == null || run == null) return null;

            AssetDatabase.DeleteAsset(controllerPath);
            var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.AddParameter(SpeedParam, AnimatorControllerParameterType.Float);

            controller.CreateBlendTreeInController("Locomotion", out var tree);
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = SpeedParam;
            tree.useAutomaticThresholds = false;

            tree.AddChild(idle, 0f);
            tree.AddChild(walk, walkSpeed);
            tree.AddChild(run, runSpeed);

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        internal static void Attach(AnimatorController controller, Transform visual)
        {
            var animator = visual.GetComponent<Animator>();
            if (animator == null) animator = Undo.AddComponent<Animator>(visual.gameObject);

            Undo.RecordObject(animator, "Configurar animaciones");
            animator.runtimeAnimatorController = controller;
            // El movimiento lo hace el CharacterController; con root motion las dos cosas se pelean.
            animator.applyRootMotion = false;
        }
    }
}
