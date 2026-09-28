using System.Linq;
using Actors;
using Flyweight;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JueguitosEditor
{
    /// <summary>
    /// Deja las animaciones de Mixamo listas para el personaje: las reimporta como Humanoid
    /// apuntando al Avatar del Business_Man, arma un blend tree de locomocion y lo engancha.
    /// </summary>
    public static class AnimationSetupTool
    {
        private const string CharacterGuid = "60482a7a49ad94cf9b0f06bfdaeb0592"; // Business_Man.fbx
        private const string AnimationsFolder = "Assets/Animations/Character";
        private const string ControllerPath = "Assets/Animations/Character/PlayerLocomotion.controller";
        private const string SpeedParam = "Speed";

        private const string IdleClip = "Rifle Idle";
        private const string WalkClip = "Rifle Walk";
        private const string RunClip = "Rifle Run";

        [MenuItem("Tools/Jueguitos/Configurar animaciones", false, 2)]
        private static void Setup()
        {
            var characterPath = AssetDatabase.GUIDToAssetPath(CharacterGuid);
            var avatar = AssetDatabase.LoadAllAssetsAtPath(characterPath).OfType<Avatar>().FirstOrDefault();
            if (avatar == null)
            {
                Debug.LogError("[Anim] El Business_Man no tiene Avatar. Corre primero 'Montar personaje y armas'.");
                return;
            }

            foreach (var name in new[] { IdleClip, WalkClip, RunClip })
                if (!ImportAsHumanoid($"{AnimationsFolder}/{name}.fbx", name)) return;

            var stats = FindPlayerStats();
            var walkSpeed = stats != null ? stats.WalkSpeed : 5f;
            var runSpeed = stats != null ? stats.RunSpeed : 10f;

            var controller = BuildController(walkSpeed, runSpeed);
            if (controller == null) return;

            WireUpScene(controller);

            Debug.Log($"[Anim] Listo. Blend tree '{SpeedParam}': 0 = Idle, {walkSpeed} = Walk, {runSpeed} = Run.");
        }

        /// <summary>
        /// Cada clip genera su propio Avatar en vez de copiar el del personaje. 'Copy From Other'
        /// exige que los transforms se llamen igual, y Mixamo usa 'mixamorig:Hips' contra el 'Hips'
        /// del Business_Man. Con dos Avatares humanoides Unity retargetea solo, que es para lo que existe.
        /// </summary>
        private static bool ImportAsHumanoid(string path, string clipName)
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
            var clips = importer.defaultClipAnimations;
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

        private static ActorStats FindPlayerStats()
        {
            var guid = AssetDatabase.FindAssets("t:PlayerStats").FirstOrDefault();
            return guid == null ? null : AssetDatabase.LoadAssetAtPath<ActorStats>(AssetDatabase.GUIDToAssetPath(guid));
        }

        private static AnimatorController BuildController(float walkSpeed, float runSpeed)
        {
            var idle = LoadClip(IdleClip);
            var walk = LoadClip(WalkClip);
            var run = LoadClip(RunClip);
            if (idle == null || walk == null || run == null) return null;

            AssetDatabase.DeleteAsset(ControllerPath);
            var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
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

        private static AnimationClip LoadClip(string name)
        {
            var path = $"{AnimationsFolder}/{name}.fbx";
            var clip = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<AnimationClip>()
                .FirstOrDefault(c => !c.name.StartsWith("__preview__"));

            if (clip == null) Debug.LogError($"[Anim] '{path}' no expuso ningun AnimationClip.");
            return clip;
        }

        private static void WireUpScene(AnimatorController controller)
        {
            var player = GameObject.Find("Player");
            var visual = player == null ? null : player.transform.Find("Visual");
            if (visual == null)
            {
                Debug.LogWarning("[Anim] Controller creado, pero no encontre 'Player/Visual' en la escena abierta. " +
                                 "Asignalo a mano al Animator.");
                return;
            }

            var animator = visual.GetComponent<Animator>();
            if (animator != null)
            {
                Undo.RecordObject(animator, "Configurar animaciones");
                animator.runtimeAnimatorController = controller;
                // El movimiento es por transform.Translate; con root motion las dos cosas se pelean.
                animator.applyRootMotion = false;
            }

            if (player.GetComponent<PlayerAnimatorDriver>() == null)
                Undo.AddComponent<PlayerAnimatorDriver>(player);

            EditorSceneManager.MarkSceneDirty(player.scene);
        }
    }
}
