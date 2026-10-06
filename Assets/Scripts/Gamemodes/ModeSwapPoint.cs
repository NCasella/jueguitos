using Interaction;
using UnityEngine;

namespace Gamemodes
{
    public class ModeSwapPoint : MonoBehaviour, IInteractable
    {
        public void Interact() => ModeManager.instance.Toggle();
    }
}
