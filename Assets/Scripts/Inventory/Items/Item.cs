using Audio;
using UnityEngine;

namespace Inventory.Items
{
    public abstract class Item : ScriptableObject
    {
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;
        [SerializeField] private bool _stackable;
        [SerializeField] private SoundEvent _pickUpSound;

        public string DisplayName => _displayName;
        public Sprite Icon => _icon;
        public bool Stackable => _stackable;
        public SoundEvent PickUpSound => _pickUpSound;
    }
}
