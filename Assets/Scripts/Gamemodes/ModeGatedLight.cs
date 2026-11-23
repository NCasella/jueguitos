using UnityEngine;

namespace Gamemodes
{
    public class ModeGatedLight : ModeBehaviour
    {
        [SerializeField] private Light _light;

        protected override void OnModeApplied(bool isActive) => _light.enabled = isActive;
    }
}
