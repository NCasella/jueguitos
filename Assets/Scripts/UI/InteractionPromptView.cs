using Actors;
using Interaction;
using UnityEngine;

namespace UI
{
    public class InteractionPromptView : MonoBehaviour
    {
        [SerializeField] private Player _player;
        [SerializeField] private GameObject _root;

        private IInteractor _interactor;

        private void Start()
        {
            _interactor = _player.Interactor;
            _interactor.OnTargetChanged += Redraw;
            Redraw();
        }

        private void OnDestroy()
        {
            if (_interactor != null) _interactor.OnTargetChanged -= Redraw;
        }

        private void Redraw() => _root.SetActive(_interactor.HasTarget);
    }
}
