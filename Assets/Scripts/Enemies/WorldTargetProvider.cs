using Life;
using UnityEngine;

namespace Enemies
{
    public class WorldTargetProvider : MonoBehaviour, ITargetProvider
    {
        [SerializeField] private Transform _player;

        private IDamageable _damageable;

        public bool HasTarget => _player != null;
        public Vector3 Position => _player.position;
        public IDamageable Damageable => _damageable;

        private void Awake()
        {
            if (_player != null) _damageable = _player.GetComponent<IDamageable>();

            foreach (var enemy in GetComponentsInChildren<Enemy>(true))
                enemy.Construct(this);
        }
    }
}
