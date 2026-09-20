using UnityEngine;

namespace Manager
{
    public class FirstPersonInputManager : ModeBehaviour
    {
        protected override void Start()
        {
            base.Start();
            // TODO: set up whatever FP mode needs
        }

        private void Update()
        {
            if (!IsActive) return;

            // TODO: first-person gameplay input goes here.
            // Different genre/controls than the TP shooter - this is where
            // "genuinely different gameplay" lives.
        }
    }
}
