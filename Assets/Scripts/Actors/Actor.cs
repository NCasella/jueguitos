using Flyweight;
using UnityEngine;

namespace Actors
{
    public class Actor:MonoBehaviour
    {
        [SerializeField] private ActorStats _stats;
        public ActorStats Stats => _stats;
    }
}