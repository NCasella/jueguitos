using System.Linq;
using UnityEngine;

namespace UI
{
    public class MapScreenToggle : MonoBehaviour
    {
        [SerializeField] private MapScreen _screen;
        [SerializeField] private KeyCode _toggle = KeyCode.M;
        [SerializeField] private KeyCode _close = KeyCode.Escape;
        [SerializeField] private KeyCode[] _floorAbove = { KeyCode.E, KeyCode.RightArrow };
        [SerializeField] private KeyCode[] _floorBelow = { KeyCode.Q, KeyCode.LeftArrow };

        private void Update()
        {
            if (Input.GetKeyDown(_toggle))
            {
                _screen.Toggle();
                return;
            }

            if (!_screen.IsOpen) return;

            if (Input.GetKeyDown(_close)) _screen.Close();
            else if (AnyPressed(_floorAbove)) _screen.ShowFloorAbove();
            else if (AnyPressed(_floorBelow)) _screen.ShowFloorBelow();
        }

        private static bool AnyPressed(KeyCode[] keys) => keys.Any(Input.GetKeyDown);
    }
}
