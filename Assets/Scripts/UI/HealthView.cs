using Actors;
using Life;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class HealthView : MonoBehaviour
    {
        [SerializeField] private Actor _actor;
        [SerializeField] private Slider _bar;

        private IDamageable _life;

        private void Start()
        {
            _life = _actor.Life;
            _life.OnLifeChanged += Redraw;
            Redraw();
        }

        private void OnDestroy()
        {
            if (_life != null) _life.OnLifeChanged -= Redraw;
        }

        private void Redraw()
        {
            _bar.maxValue = _life.MaxLife;
            _bar.value = _life.Life;
        }
    }
}
