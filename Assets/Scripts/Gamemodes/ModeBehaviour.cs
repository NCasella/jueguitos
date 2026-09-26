using Core;
using UnityEngine;

namespace Gamemodes
{
    /// <summary>
    /// Base for any component that should only run in one game mode.
    /// Subclasses check <see cref="IsActive"/> (e.g. early-return in Update)
    /// or override <see cref="OnModeApplied"/> to react to becoming active/inactive.
    /// </summary>
    public abstract class ModeBehaviour : MonoBehaviour
    {
        [SerializeField] private GameMode _activeMode;

        protected GameMode ActiveMode => _activeMode;
        protected bool IsActive { get; private set; }

        protected virtual void Start()
        {
            ActionsManager.instance.OnModeChanged += HandleModeChanged;
            HandleModeChanged(ModeManager.instance.CurrentMode); // sync to current state now
        }

        protected virtual void OnDestroy()
        {
            if (ActionsManager.instance != null)
                ActionsManager.instance.OnModeChanged -= HandleModeChanged;
        }

        private void HandleModeChanged(GameMode mode)
        {
            IsActive = mode == _activeMode;
            OnModeApplied(IsActive);
        }

        // override to react to becoming active/inactive (e.g. hide a mesh)
        protected virtual void OnModeApplied(bool isActive) { }
    }
}
