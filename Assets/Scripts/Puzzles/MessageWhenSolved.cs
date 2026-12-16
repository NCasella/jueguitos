using Core;
using Objectives;
using UnityEngine;

namespace Puzzles
{
    public class MessageWhenSolved : MonoBehaviour
    {
        [SerializeField] private GameObject _objective;
        [SerializeField, TextArea] private string _message;

        private IObjective _source;

        private void Awake()
        {
            _source = _objective != null ? _objective.GetComponent<IObjective>() : null;

            if (_source == null)
            {
                Debug.LogError($"{nameof(MessageWhenSolved)} on '{name}' needs an {nameof(IObjective)} on '{nameof(_objective)}'.", this);
                enabled = false;
                return;
            }

            _source.OnCompleted += Announce;
        }

        private void OnDestroy()
        {
            if (_source != null) _source.OnCompleted -= Announce;
        }

        private void Announce() => ActionsManager.instance.ActionMessageRequested(_message);
    }
}
