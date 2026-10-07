using System.Collections.Generic;
using UnityEngine;

namespace Actors.AI
{
    public static class Noise
    {
        private static readonly Dictionary<INoiseListener, Transform> _listeners = new();
        private static readonly List<INoiseListener> _inRange = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetListeners() => _listeners.Clear();

        public static void Register(INoiseListener listener, Transform body) => _listeners[listener] = body;

        public static void Unregister(INoiseListener listener) => _listeners.Remove(listener);

        public static void Emit(Vector3 source, float radius)
        {
            _inRange.Clear();
            foreach (var (listener, body) in _listeners)
                if (body != null && (body.position - source).sqrMagnitude <= radius * radius) _inRange.Add(listener);

            foreach (var listener in _inRange) listener.Hear(source);
        }
    }
}
