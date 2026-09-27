using Actors;
using Strategy.Movement;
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
        private const string ControllerPath = AnimationsFolder + "/PlayerLocomotion.controller";

        private const string IdleClip = "Rifle Idle";
        private const string WalkClip = "Rifle Walk";
        private const string RunClip = "Rifle Run";

        [MenuItem("Tools/Jueguitos/Configurar animaciones", false, 2)]
        private static void Setup()
        {
            var characterPath = AssetDatabase.GUIDToAssetPath(CharacterGuid);
            if (LocomotionSetup.FindAvatar(characterPath) == null)
            {
                Debug.LogError("[Anim] El Business_Man no tiene Avatar. Corre primero 'Montar personaje y armas'.");
                return;
            }

            foreach (var name in new[] { IdleClip, WalkClip, RunClip })
                if (!LocomotionSetup.ImportClipAsHumanoid(ClipPath(name), name)) return;

            var stats = FindPlayerStats();
            var walkSpeed = stats != null ? stats.WalkSpeed : 5f;
            var runSpeed = stats != null ? stats.RunSpeed : 10f;

            var controller = LocomotionSetup.BuildBlendTree(ControllerPath,
                LocomotionSetup.LoadClip(ClipPath(IdleClip)),
                LocomotionSetup.LoadClip(ClipPath(WalkClip)),
                LocomotionSetup.LoadClip(ClipPath(RunClip)),
                walkSpeed, runSpeed);

            if (controller == null) return;

            WireUpScene(controller);

            Debug.Log($"[Anim] Listo. Blend tree '{LocomotionSetup.SpeedParam}': " +
                      $"0 = Idle, {walkSpeed} = Walk, {runSpeed} = Run.");
        }

        private static string ClipPath(string name) => $"{AnimationsFolder}/{name}.fbx";

        private static ActorStats FindPlayerStats()
        {
            var player = GameObject.Find("Player");
            var walk = player == null ? null : player.GetComponent<Walk>();
            return walk == null ? null : walk.Stats;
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

            LocomotionSetup.Attach(controller, visual);

            if (player.GetComponent<LocomotionAnimatorDriver>() == null)
                Undo.AddComponent<LocomotionAnimatorDriver>(player);

            EditorSceneManager.MarkSceneDirty(player.scene);
        }
    }
}
