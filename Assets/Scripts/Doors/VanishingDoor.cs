using Audio;
using UnityEngine;

namespace Doors
{
    public class VanishingDoor : MonoBehaviour, IOpenable
    {
        [SerializeField] private SoundEvent _vanishSound;

        public bool IsOpen => !gameObject.activeSelf;

        public void Open()
        {
            if (IsOpen) return;

            AudioManager.instance.Play(_vanishSound, transform.position);
            gameObject.SetActive(false);
        }
    }
}
