using Flyweight;
using Life;
using UnityEngine;

namespace Actors
{
    public abstract class Actor : MonoBehaviour
    {
        [SerializeField] private ActorStats _stats;

        public ActorStats Stats => _stats;
        public IDamageable Life { get; private set; }

        protected virtual void Awake()
        {
            Life = GetComponentInChildren<IDamageable>(true);
        }
    }
}
